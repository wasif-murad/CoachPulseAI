using System.ComponentModel.DataAnnotations;

namespace CoachPulseAI.Models;

public class Teacher
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string SubjectSpecialty { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress, StringLength(120)]
    public string? Email { get; set; }

    [Range(0, 500000)]
    public decimal MonthlySalary { get; set; }

    public DateTime JoinedDate { get; set; } = DateTime.Today;

    public ICollection<CourseBatch> Batches { get; set; } = new List<CourseBatch>();
}
