using System.ComponentModel.DataAnnotations;

namespace CoachPulseAI.Models;

public class Attendance
{
    public int Id { get; set; }

    [Required]
    public int StudentId { get; set; }
    public Student? Student { get; set; }

    [Required]
    public int CourseBatchId { get; set; }
    public CourseBatch? CourseBatch { get; set; }

    public DateTime Date { get; set; } = DateTime.Today;

    public bool IsPresent { get; set; } = true;

    [StringLength(150)]
    public string? Remarks { get; set; }
}
