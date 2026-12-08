using CoachPulseAI.Data;
using CoachPulseAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CoachPulseAI.Controllers;

[Authorize]
public class BatchesController : Controller
{
    private readonly AppDbContext _db;
    public BatchesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var batches = await _db.CourseBatches.Include(b => b.Teacher).Include(b => b.Students).OrderBy(b => b.Id).ToListAsync();
        return View(batches);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Teachers = new SelectList(await _db.Teachers.ToListAsync(), "Id", "FullName");
        return View(new CourseBatch());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CourseBatch batch)
    {
        if (ModelState.IsValid)
        {
            _db.CourseBatches.Add(batch);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Batch '{batch.BatchName}' created.";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Teachers = new SelectList(await _db.Teachers.ToListAsync(), "Id", "FullName", batch.TeacherId);
        return View(batch);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var batch = await _db.CourseBatches.FindAsync(id);
        if (batch == null) return NotFound();
        ViewBag.Teachers = new SelectList(await _db.Teachers.ToListAsync(), "Id", "FullName", batch.TeacherId);
        return View(batch);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, CourseBatch batch)
    {
        if (id != batch.Id) return BadRequest();
        if (ModelState.IsValid)
        {
            _db.Update(batch);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Batch '{batch.BatchName}' updated.";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Teachers = new SelectList(await _db.Teachers.ToListAsync(), "Id", "FullName", batch.TeacherId);
        return View(batch);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var batch = await _db.CourseBatches.FindAsync(id);
        if (batch != null)
        {
            _db.CourseBatches.Remove(batch);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Batch '{batch.BatchName}' deleted.";
        }
        return RedirectToAction(nameof(Index));
    }
}
