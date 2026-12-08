using CoachPulseAI.Data;
using CoachPulseAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CoachPulseAI.Controllers;

[Authorize]
public class FeesController : Controller
{
    private readonly AppDbContext _db;
    public FeesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? status)
    {
        var query = _db.FeePayments.Include(f => f.Student).ThenInclude(s => s!.CourseBatch).AsQueryable();
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(f => f.Status == status);

        ViewBag.Status = status;
        var list = await query.OrderByDescending(f => f.PaymentDate).ToListAsync();
        ViewBag.TotalCollected = list.Sum(f => f.AmountPaid);
        ViewBag.TotalDue = list.Sum(f => Math.Max(0, f.AmountDue - f.AmountPaid));
        return View(list);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Students = new SelectList(await _db.Students.OrderBy(s => s.FullName).ToListAsync(), "Id", "FullName");
        return View(new FeePayment());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(FeePayment fee)
    {
        fee.Status = fee.AmountPaid >= fee.AmountDue ? "Paid" : (fee.AmountPaid > 0 ? "Partial" : "Unpaid");
        if (ModelState.IsValid)
        {
            _db.FeePayments.Add(fee);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Fee record saved.";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Students = new SelectList(await _db.Students.OrderBy(s => s.FullName).ToListAsync(), "Id", "FullName", fee.StudentId);
        return View(fee);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> MarkPaid(int id)
    {
        var fee = await _db.FeePayments.FindAsync(id);
        if (fee != null)
        {
            fee.AmountPaid = fee.AmountDue;
            fee.Status = "Paid";
            fee.PaymentDate = DateTime.Today;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Payment marked as fully Paid.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var fee = await _db.FeePayments.FindAsync(id);
        if (fee != null)
        {
            _db.FeePayments.Remove(fee);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Fee record deleted.";
        }
        return RedirectToAction(nameof(Index));
    }
}
