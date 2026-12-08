using System.ComponentModel.DataAnnotations;

namespace CoachPulseAI.Models;

public class Student
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string RollNumber { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [StringLength(20)]
    public string? GuardianPhone { get; set; }

    [EmailAddress, StringLength(120)]
    public string? Email { get; set; }

    public DateTime AdmissionDate { get; set; } = DateTime.Today;

    [StringLength(20)]
    public string Status { get; set; } = "Active"; // Active, Inactive, Completed

    public int? CourseBatchId { get; set; }
    public CourseBatch? CourseBatch { get; set; }

    public ICollection<FeePayment> FeePayments { get; set; } = new List<FeePayment>();
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    public ICollection<ExamResult> ExamResults { get; set; } = new List<ExamResult>();
}
