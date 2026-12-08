using CoachPulseAI.Data;
using CoachPulseAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoachPulseAI.Controllers;

[Authorize]
public class TeachersController : Controller
{
    private readonly AppDbContext _db;
    public TeachersController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var teachers = await _db.Teachers.Include(t => t.Batches).OrderBy(t => t.Id).ToListAsync();
        return View(teachers);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View(new Teacher());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(Teacher teacher)
    {
        if (ModelState.IsValid)
        {
            _db.Teachers.Add(teacher);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Teacher '{teacher.FullName}' added.";
            return RedirectToAction(nameof(Index));
        }
        return View(teacher);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var teacher = await _db.Teachers.FindAsync(id);
        if (teacher == null) return NotFound();
        return View(teacher);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, Teacher teacher)
    {
        if (id != teacher.Id) return BadRequest();
        if (ModelState.IsValid)
        {
            _db.Update(teacher);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Teacher '{teacher.FullName}' updated.";
            return RedirectToAction(nameof(Index));
        }
        return View(teacher);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var teacher = await _db.Teachers.FindAsync(id);
        if (teacher != null)
        {
            _db.Teachers.Remove(teacher);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Teacher '{teacher.FullName}' deleted.";
        }
        return RedirectToAction(nameof(Index));
    }
}
