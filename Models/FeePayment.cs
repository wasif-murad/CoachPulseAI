using System.ComponentModel.DataAnnotations;

namespace CoachPulseAI.Models;

public class FeePayment
{
    public int Id { get; set; }

    [Required]
    public int StudentId { get; set; }
    public Student? Student { get; set; }

    [Required, StringLength(30)]
    public string MonthYear { get; set; } = DateTime.Now.ToString("MMMM yyyy");

    [Range(0, 100000)]
    public decimal AmountDue { get; set; }

    [Range(0, 100000)]
    public decimal AmountPaid { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = "Unpaid"; // Paid, Partial, Unpaid

    public DateTime PaymentDate { get; set; } = DateTime.Today;

    [StringLength(200)]
    public string? Remarks { get; set; }
}
