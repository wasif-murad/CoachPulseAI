using System.Globalization;
using CoachPulseAI.Data;
using CoachPulseAI.Models;
using CoachPulseAI.Services.Payments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoachPulseAI.Controllers;

[Authorize]
public sealed class PaymentsController : Controller
{
    private readonly AppDbContext _db;
    private readonly SslCommerzGateway _gateway;
    private readonly IConfiguration _config;
    private readonly ILogger<PaymentsController> _logger;
    public PaymentsController(AppDbContext db, SslCommerzGateway gateway, IConfiguration config, ILogger<PaymentsController> logger) { _db=db; _gateway=gateway; _config=config; _logger=logger; }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(int feeId)
    {
        var fee = await _db.FeePayments.Include(f => f.Student).FirstOrDefaultAsync(f => f.Id == feeId);
        if (fee == null) return NotFound();
        var due = Math.Max(0, fee.AmountDue - fee.AmountPaid);
        if (due <= 0) return BadRequest("This fee has no outstanding balance.");
        var tranId = "CP" + Guid.NewGuid().ToString("N")[..22].ToUpperInvariant();
        var tx = new GatewayTransaction { TransactionId=tranId, FeePaymentId=fee.Id, Amount=due, Status="Pending" };
        _db.GatewayTransactions.Add(tx); await _db.SaveChangesAsync();
        try
        {
            var baseUrl = _config["Payments:PublicBaseUrl"]?.TrimEnd('/');
            if (string.IsNullOrWhiteSpace(baseUrl) || !Uri.TryCreate(baseUrl, UriKind.Absolute, out var publicUri) || publicUri.Scheme != Uri.UriSchemeHttps)
                return BadRequest("Configure Payments:PublicBaseUrl with the public HTTPS application URL before enabling checkout.");
            var url = await _gateway.CreateSessionAsync(tranId, due, fee.Student?.FullName ?? "Customer", fee.Student?.Email ?? "", fee.Student?.Phone ?? "", baseUrl+"/Payments/Success", baseUrl+"/Payments/Failed", baseUrl+"/Payments/Cancelled", baseUrl+"/Payments/Ipn");
            if (string.IsNullOrWhiteSpace(url)) { tx.Status="GatewayError"; await _db.SaveChangesAsync(); return StatusCode(502,"Payment provider did not create a checkout session."); }
            return Redirect(url);
        }
        catch (Exception ex) { _logger.LogError(ex,"Payment checkout initiation failed for {TransactionId}",tranId); tx.Status="GatewayError"; await _db.SaveChangesAsync(); return StatusCode(502,"Unable to start payment. Please try again later."); }
    }

    [AllowAnonymous, HttpPost, IgnoreAntiforgeryToken]
    public Task<IActionResult> Success() => VerifyAndUpdate();
    [AllowAnonymous, HttpPost, IgnoreAntiforgeryToken]
    public async Task<IActionResult> Failed() { await SetStatus("Failed"); return RedirectToAction("Index","Fees"); }
    [AllowAnonymous, HttpPost, IgnoreAntiforgeryToken]
    public async Task<IActionResult> Cancelled() { await SetStatus("Cancelled"); return RedirectToAction("Index","Fees"); }
    [AllowAnonymous, HttpPost, IgnoreAntiforgeryToken]
    public Task<IActionResult> Ipn() => VerifyAndUpdate();

    private async Task<IActionResult> VerifyAndUpdate()
    {
        var tranId = Request.Form["tran_id"].ToString();
        var valId = Request.Form["val_id"].ToString();
        if (string.IsNullOrWhiteSpace(tranId) || string.IsNullOrWhiteSpace(valId)) return BadRequest();
        var tx = await _db.GatewayTransactions.Include(t=>t.FeePayment).FirstOrDefaultAsync(t=>t.TransactionId==tranId);
        if (tx == null || tx.Status == "Paid") return tx?.Status == "Paid" ? RedirectToAction("Index","Fees") : NotFound();
        try
        {
            using var validation = await _gateway.ValidateAsync(valId);
            if (validation == null) return StatusCode(502,"Payment verification is temporarily unavailable.");
            var root = validation.RootElement;
            string Read(string key) => root.TryGetProperty(key,out var v) ? v.ToString() : "";
            var status = Read("status");
            var verifiedTran = Read("tran_id");
            var currency = Read("currency");
            var amountText = Read("amount");
            if ((status == "VALID" || status == "VALIDATED") && verifiedTran == tx.TransactionId && currency == "BDT" && decimal.TryParse(amountText, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount) && amount == tx.Amount)
            {
                await using var dbtx = await _db.Database.BeginTransactionAsync();
                // Atomic state transition prevents duplicate callback/IPN delivery from crediting twice.
                var claimed = await _db.GatewayTransactions.Where(t => t.Id == tx.Id && t.Status == "Pending")
                    .ExecuteUpdateAsync(setters => setters.SetProperty(t => t.Status, "Paid")
                        .SetProperty(t => t.ValidationId, valId).SetProperty(t => t.VerifiedAtUtc, DateTime.UtcNow));
                if (claimed == 0) { await dbtx.RollbackAsync(); return RedirectToAction("Index", "Fees"); }
                var fee = await _db.FeePayments.FirstAsync(f => f.Id == tx.FeePaymentId);
                fee.AmountPaid=Math.Min(fee.AmountDue, fee.AmountPaid+tx.Amount); fee.Status=fee.AmountPaid>=fee.AmountDue?"Paid":"Partial"; fee.PaymentDate=DateTime.Today;
                await _db.SaveChangesAsync(); await dbtx.CommitAsync();
                return RedirectToAction("Index","Fees");
            }
            await _db.GatewayTransactions.Where(t => t.Id == tx.Id && t.Status == "Pending")
                .ExecuteUpdateAsync(setters => setters.SetProperty(t => t.Status, "Rejected").SetProperty(t => t.ValidationId, valId));
            return BadRequest("Payment could not be verified. No fee balance was changed.");
        }
        catch(Exception ex) { _logger.LogError(ex,"Payment validation failed for {TransactionId}",tranId); return StatusCode(502,"Payment verification failed. Contact the administrator with your transaction reference."); }
    }

    private async Task SetStatus(string status)
    {
        var id=Request.Form["tran_id"].ToString();
        var tx=await _db.GatewayTransactions.FirstOrDefaultAsync(t=>t.TransactionId==id);
        if(tx!=null && tx.Status=="Pending") { tx.Status=status; await _db.SaveChangesAsync(); }
    }
}
