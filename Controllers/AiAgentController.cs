using System.Security.Claims;
using CoachPulseAI.Data;
using CoachPulseAI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoachPulseAI.Controllers;

[Authorize]
public class AiAgentController : Controller
{
    private readonly ICoachingAiAgentService _aiService;
    private readonly AppDbContext _db;
    public AiAgentController(ICoachingAiAgentService aiService, AppDbContext db) { _aiService = aiService; _db = db; }

    public async Task<IActionResult> Index()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        var history = await _db.AiChatLogs.AsNoTracking().Where(c => c.UserEmail == email).OrderByDescending(c => c.CreatedAt).Take(30).ToListAsync();
        history.Reverse();
        return View(history);
    }

    public sealed class AskRequest { public string Query { get; set; } = string.Empty; }

    [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(4096), Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("ai")]
    public async Task<IActionResult> Ask([FromBody] AskRequest? request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Query)) return BadRequest(new { error = "Please enter a question." });
        if (request.Query.Length > 300) return BadRequest(new { error = "Please keep your question within 300 characters." });
        var email = User.FindFirstValue(ClaimTypes.Email) ?? "unknown";
        var role = User.FindFirstValue(ClaimTypes.Role) ?? "Staff";
        var reply = await _aiService.AskAsync(request.Query.Trim(), email, role);
        return Json(new { answer = reply.Answer, mode = reply.ModeUsed, timestamp = DateTime.Now.ToString("hh:mm tt") });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ClearHistory()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        var logs = await _db.AiChatLogs.Where(c => c.UserEmail == email).ToListAsync();
        _db.AiChatLogs.RemoveRange(logs); await _db.SaveChangesAsync();
        TempData["Success"] = "Your AI chat history was cleared.";
        return RedirectToAction(nameof(Index));
    }
}
