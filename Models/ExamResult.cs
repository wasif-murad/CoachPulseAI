using System.ComponentModel.DataAnnotations;

namespace CoachPulseAI.Models;

public class ExamResult
{
    public int Id { get; set; }

    [Required]
    public int StudentId { get; set; }
    public Student? Student { get; set; }

    [Required, StringLength(100)]
    public string ExamName { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Subject { get; set; } = string.Empty;

    [Range(0, 1000)]
    public double MarksObtained { get; set; }

    [Range(1, 1000)]
    public double TotalMarks { get; set; } = 100;

    public DateTime ExamDate { get; set; } = DateTime.Today;

    public double Percentage => TotalMarks > 0 ? Math.Round((MarksObtained / TotalMarks) * 100, 1) : 0;

    public string Grade => Percentage switch
    {
        >= 80 => "A+",
        >= 70 => "A",
        >= 60 => "A-",
        >= 50 => "B",
        >= 40 => "C",
        >= 33 => "D",
        _ => "F"
    };
}
