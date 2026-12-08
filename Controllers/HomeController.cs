using CoachPulseAI.Data;
using CoachPulseAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoachPulseAI.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly AppDbContext _db;
    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var students = await _db.Students.ToListAsync();
        var batches = await _db.CourseBatches.Include(b => b.Students).ToListAsync();
        var fees = await _db.FeePayments.Include(f => f.Student).ToListAsync();
        var attendances = await _db.Attendances.ToListAsync();
        var exams = await _db.ExamResults.Include(e => e.Student).OrderByDescending(e => e.MarksObtained).Take(5).ToListAsync();

        var presentCount = attendances.Count(a => a.IsPresent);
        var attRate = attendances.Count > 0 ? Math.Round((double)presentCount / attendances.Count * 100, 1) : 0;

        var vm = new DashboardViewModel
        {
            TotalStudents = students.Count,
            ActiveStudents = students.Count(s => s.Status == "Active"),
            TotalBatches = batches.Count,
            TotalTeachers = await _db.Teachers.CountAsync(),
            TotalFeeCollected = fees.Sum(f => f.AmountPaid),
            TotalFeePending = fees.Sum(f => Math.Max(0, f.AmountDue - f.AmountPaid)),
            OverallAttendanceRate = attRate,
            TotalAiQueries = await _db.AiChatLogs.CountAsync(),
            PendingFees = fees.Where(f => f.Status != "Paid").OrderByDescending(f => f.AmountDue - f.AmountPaid).Take(6).ToList(),
            TopResults = exams,
            BatchLabels = batches.Select(b => b.BatchName).ToList(),
            BatchStudentCounts = batches.Select(b => b.Students.Count).ToList(),
            FeeStatusLabels = new List<string> { "Paid", "Partial", "Unpaid" },
            FeeStatusCounts = new List<int>
            {
                fees.Count(f => f.Status == "Paid"),
                fees.Count(f => f.Status == "Partial"),
                fees.Count(f => f.Status == "Unpaid")
            }
        };

        return View(vm);
    }

    public IActionResult Error() => View();
}
