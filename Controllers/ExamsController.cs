using CoachPulseAI.Data;
using CoachPulseAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CoachPulseAI.Controllers;

[Authorize]
public class ExamsController : Controller
{
    private readonly AppDbContext _db;
    public ExamsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var results = await _db.ExamResults.Include(e => e.Student).OrderByDescending(e => e.ExamDate).ThenByDescending(e => e.MarksObtained).ToListAsync();
        return View(results);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Students = new SelectList(await _db.Students.OrderBy(s => s.FullName).ToListAsync(), "Id", "FullName");
        return View(new ExamResult());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> Create(ExamResult result)
    {
        if (ModelState.IsValid)
        {
            _db.ExamResults.Add(result);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Exam result recorded.";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Students = new SelectList(await _db.Students.OrderBy(s => s.FullName).ToListAsync(), "Id", "FullName", result.StudentId);
        return View(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.ExamResults.FindAsync(id);
        if (item != null)
        {
            _db.ExamResults.Remove(item);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Exam result deleted.";
        }
        return RedirectToAction(nameof(Index));
    }
}
