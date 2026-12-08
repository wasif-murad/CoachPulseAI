using CoachPulseAI.Data;
using CoachPulseAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CoachPulseAI.Controllers;

[Authorize]
public class AttendanceController : Controller
{
    private readonly AppDbContext _db;
    public AttendanceController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(int? batchId)
    {
        var query = _db.Attendances.Include(a => a.Student).Include(a => a.CourseBatch).AsQueryable();
        if (batchId.HasValue) query = query.Where(a => a.CourseBatchId == batchId);

        ViewBag.Batches = new SelectList(await _db.CourseBatches.ToListAsync(), "Id", "BatchName", batchId);
        return View(await query.OrderByDescending(a => a.Date).ThenBy(a => a.Student!.RollNumber).Take(100).ToListAsync());
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Staff,Teacher")]
    public async Task<IActionResult> Take(int? batchId)
    {
        var batches = await _db.CourseBatches.ToListAsync();
        var selectedBatchId = batchId ?? batches.FirstOrDefault()?.Id ?? 0;

        ViewBag.Batches = new SelectList(batches, "Id", "BatchName", selectedBatchId);
        ViewBag.SelectedBatchId = selectedBatchId;

        var students = await _db.Students
            .Where(s => s.CourseBatchId == selectedBatchId && s.Status == "Active")
            .OrderBy(s => s.RollNumber)
            .ToListAsync();

        return View(students);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Staff,Teacher")]
    public async Task<IActionResult> Take(int batchId, DateTime date, List<int> presentStudentIds)
    {
        var students = await _db.Students.Where(s => s.CourseBatchId == batchId && s.Status == "Active").ToListAsync();

        // Remove existing attendance for same batch & date to avoid duplicates
        var existing = await _db.Attendances.Where(a => a.CourseBatchId == batchId && a.Date.Date == date.Date).ToListAsync();
        if (existing.Any()) _db.Attendances.RemoveRange(existing);

        foreach (var s in students)
        {
            _db.Attendances.Add(new Attendance
            {
                StudentId = s.Id,
                CourseBatchId = batchId,
                Date = date.Date,
                IsPresent = presentStudentIds.Contains(s.Id),
                Remarks = presentStudentIds.Contains(s.Id) ? "Present" : "Absent"
            });
        }

        await _db.SaveChangesAsync();
        TempData["Success"] = $"Attendance saved for {date:dd MMM yyyy} ({presentStudentIds.Count}/{students.Count} present).";
        return RedirectToAction(nameof(Index), new { batchId });
    }
}
