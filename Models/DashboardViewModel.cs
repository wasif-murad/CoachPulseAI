namespace CoachPulseAI.Models;

public class DashboardViewModel
{
    public int TotalStudents { get; set; }
    public int ActiveStudents { get; set; }
    public int TotalBatches { get; set; }
    public int TotalTeachers { get; set; }
    public decimal TotalFeeCollected { get; set; }
    public decimal TotalFeePending { get; set; }
    public double OverallAttendanceRate { get; set; }
    public int TotalAiQueries { get; set; }

    public List<FeePayment> PendingFees { get; set; } = new();
    public List<ExamResult> TopResults { get; set; } = new();
    public List<string> BatchLabels { get; set; } = new();
    public List<int> BatchStudentCounts { get; set; } = new();
    public List<string> FeeStatusLabels { get; set; } = new();
    public List<int> FeeStatusCounts { get; set; } = new();
}
