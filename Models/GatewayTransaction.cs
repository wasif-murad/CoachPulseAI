using System.ComponentModel.DataAnnotations;

namespace CoachPulseAI.Models;

public class GatewayTransaction
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string TransactionId { get; set; } = string.Empty;
    [Required, StringLength(30)] public string Gateway { get; set; } = "SSLCommerz";
    [Required, StringLength(20)] public string Status { get; set; } = "Pending";
    public int FeePaymentId { get; set; }
    public FeePayment? FeePayment { get; set; }
    public decimal Amount { get; set; }
    [StringLength(80)] public string? ValidationId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? VerifiedAtUtc { get; set; }
}
