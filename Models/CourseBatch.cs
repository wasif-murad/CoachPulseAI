using System.ComponentModel.DataAnnotations;

namespace CoachPulseAI.Models;

public class CourseBatch
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string BatchName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Subject { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string Schedule { get; set; } = string.Empty; // e.g., Sat-Mon-Wed 4:00 PM

    [Range(0, 100000)]
    public decimal MonthlyFee { get; set; }

    [Range(1, 500)]
    public int MaxCapacity { get; set; } = 40;

    public int? TeacherId { get; set; }
    public Teacher? Teacher { get; set; }

    public ICollection<Student> Students { get; set; } = new List<Student>();
}
