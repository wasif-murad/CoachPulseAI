using CoachPulseAI.Data;
using CoachPulseAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CoachPulseAI.Controllers;

[Authorize]
public class StudentsController : Controller
{
    private readonly AppDbContext _db;
    public StudentsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search, int? batchId, string? status)
    {
        var query = _db.Students.Include(s => s.CourseBatch).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(s => s.FullName.ToLower().Contains(search.ToLower()) || s.RollNumber.ToLower().Contains(search.ToLower()) || s.Phone.Contains(search));

        if (batchId.HasValue)
            query = query.Where(s => s.CourseBatchId == batchId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(s => s.Status == status);

        ViewBag.Batches = new SelectList(await _db.CourseBatches.ToListAsync(), "Id", "BatchName", batchId);
        ViewBag.Search = search;
        ViewBag.Status = status;

        return View(await query.OrderByDescending(s => s.Id).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var student = await _db.Students
            .Include(s => s.CourseBatch)
            .Include(s => s.FeePayments)
            .Include(s => s.ExamResults)
            .Include(s => s.Attendances)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null) return NotFound();
        return View(student);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Batches = new SelectList(await _db.CourseBatches.ToListAsync(), "Id", "BatchName");
        return View(new Student { RollNumber = $"CP-{Random.Shared.Next(1011, 9999)}" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(Student student)
    {
        if (ModelState.IsValid)
        {
            _db.Students.Add(student);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Student '{student.FullName}' added successfully.";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Batches = new SelectList(await _db.CourseBatches.ToListAsync(), "Id", "BatchName", student.CourseBatchId);
        return View(student);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var student = await _db.Students.FindAsync(id);
        if (student == null) return NotFound();
        ViewBag.Batches = new SelectList(await _db.CourseBatches.ToListAsync(), "Id", "BatchName", student.CourseBatchId);
        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, Student student)
    {
        if (id != student.Id) return BadRequest();
        if (ModelState.IsValid)
        {
            _db.Update(student);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Student '{student.FullName}' updated.";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Batches = new SelectList(await _db.CourseBatches.ToListAsync(), "Id", "BatchName", student.CourseBatchId);
        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await _db.Students.FindAsync(id);
        if (student != null)
        {
            _db.Students.Remove(student);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Student '{student.FullName}' deleted.";
        }
        return RedirectToAction(nameof(Index));
    }
}
