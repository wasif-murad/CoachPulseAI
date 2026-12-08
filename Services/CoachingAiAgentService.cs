using System.Text;
using System.Text.RegularExpressions;
using CoachPulseAI.Data;
using CoachPulseAI.Models;
using Microsoft.EntityFrameworkCore;

namespace CoachPulseAI.Services;

/// <summary>Deterministic, database-grounded query service. It never invents records or exposes a full database dump to an LLM.</summary>
public sealed class CoachingAiAgentService : ICoachingAiAgentService
{
    private readonly AppDbContext _db;
    private readonly ILogger<CoachingAiAgentService> _logger;

    public CoachingAiAgentService(AppDbContext db, ILogger<CoachingAiAgentService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<AiAgentReply> AskAsync(string userQuery, string userEmail, string userRole)
    {
        var query = Normalize(userQuery);
        string answer;
        try
        {
            // Resolve a named student first, but only return the field the user requested.
            var students = await _db.Students.AsNoTracking().Include(s => s.CourseBatch)
                .OrderBy(s => s.FullName).ToListAsync();
            var matchedStudents = students.Where(s => query.Contains(Normalize(s.FullName)) || query.Contains(Normalize(s.RollNumber)) || Has(query, Normalize(s.FullName).Split(' ')[0])).ToList();
            var student = matchedStudents.FirstOrDefault(s => query.Contains(Normalize(s.FullName)) || query.Contains(Normalize(s.RollNumber)));
            if (student == null && matchedStudents.Count == 1) student = matchedStudents[0];

            if (student != null)
                answer = await AnswerStudentQuestion(query, student);
            else if (matchedStudents.Count > 1)
                answer = "More than one student matches that name. Please include the student's full name or roll number.";
            else if (Has(query, "fee", "fees", "due", "unpaid", "payment", "baki", "taka", "collection", "revenue"))
                answer = await FeeSummary(query);
            else if (Has(query, "student", "students", "shikkharthi", "shikkharthi der"))
                answer = await StudentList(query);
            else if (Has(query, "attendance", "absent", "present", "anuposthit", "uposthiti"))
                answer = await AttendanceSummary(query);
            else if (Has(query, "exam", "result", "marks", "score", "grade", "top", "best"))
                answer = await ExamSummary(query);
            else if (Has(query, "batch", "batches", "course", "schedule", "routine", "class"))
                answer = await BatchSummary(query);
            else if (Has(query, "teacher", "teachers", "faculty", "sir", "salary"))
                answer = await TeacherSummary(query);
            else if (Has(query, "overview", "summary", "dashboard", "total", "report"))
                answer = await Overview();
            else
                answer = "I can help with information stored in CoachPulse: students, fees, attendance, exam results, batches, and teachers. Please ask a specific question about one of these areas.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CoachPulse AI query failed for {UserEmail}", userEmail);
            answer = "I couldn't retrieve that information from the database right now. Please try again in a moment or contact the administrator if the issue continues.";
        }

        try
        {
            _db.AiChatLogs.Add(new AiChatLog { UserEmail = userEmail, UserRole = userRole,
                UserQuery = userQuery.Length > 500 ? userQuery[..500] : userQuery,
                AiResponse = answer, ModeUsed = "Live database query", CreatedAt = DateTime.UtcNow });
            await _db.SaveChangesAsync();
        }
        catch (Exception ex) { _logger.LogWarning(ex, "Could not save AI chat log."); }

        return new AiAgentReply { Answer = answer, ModeUsed = "Live database query" };
    }

    private async Task<string> AnswerStudentQuestion(string q, Student s)
    {
        if (Has(q, "fee", "due", "payment", "baki"))
        {
            var fees = await _db.FeePayments.AsNoTracking().Where(f => f.StudentId == s.Id).ToListAsync();
            if (!fees.Any()) return $"No fee records were found for {s.FullName} ({s.RollNumber}).";
            var due = fees.Sum(f => Math.Max(0, f.AmountDue - f.AmountPaid));
            return $"{s.FullName} ({s.RollNumber})\nPending fee: {due:N0} BDT\nFee records: {fees.Count}";
        }
        if (Has(q, "attendance", "absent", "present", "uposthiti"))
        {
            var rows = await _db.Attendances.AsNoTracking().Where(a => a.StudentId == s.Id).ToListAsync();
            if (!rows.Any()) return $"No attendance records were found for {s.FullName} ({s.RollNumber}).";
            var present = rows.Count(a => a.IsPresent);
            return $"{s.FullName} ({s.RollNumber})\nAttendance: {present}/{rows.Count} ({(double)present / rows.Count:P1})";
        }
        if (Has(q, "exam", "result", "marks", "score", "grade"))
        {
            var rows = await _db.ExamResults.AsNoTracking().Where(e => e.StudentId == s.Id).OrderByDescending(e => e.ExamDate).Take(5).ToListAsync();
            if (!rows.Any()) return $"No exam results were found for {s.FullName} ({s.RollNumber}).";
            return string.Join("\n", rows.Select(e => $"{e.ExamName} — {e.Subject}: {e.MarksObtained}/{e.TotalMarks} ({e.Percentage:N1}%, Grade {e.Grade})"));
        }
        if (Has(q, "phone", "mobile", "contact")) return $"{s.FullName} ({s.RollNumber}) — Phone: {s.Phone}";
        return $"Student: {s.FullName}\nRoll: {s.RollNumber}\nBatch: {s.CourseBatch?.BatchName ?? "Not assigned"}\nStatus: {s.Status}";
    }

    private async Task<string> StudentList(string q)
    {
        var rows = await _db.Students.AsNoTracking().Include(s => s.CourseBatch).OrderBy(s => s.FullName).Take(30).ToListAsync();
        if (Has(q, "active")) rows = rows.Where(s => s.Status.Equals("Active", StringComparison.OrdinalIgnoreCase)).ToList();
        if (Has(q, "inactive")) rows = rows.Where(s => s.Status.Equals("Inactive", StringComparison.OrdinalIgnoreCase)).ToList();
        return rows.Count == 0 ? "No matching students were found." : string.Join("\n", rows.Select(s => $"{s.FullName} ({s.RollNumber}) — {s.CourseBatch?.BatchName ?? "No batch"} — {s.Status}"));
    }

    private async Task<string> FeeSummary(string q)
    {
        var rows = await _db.FeePayments.AsNoTracking().Include(f => f.Student).ToListAsync();
        if (!rows.Any()) return "No fee records were found in the database.";
        var pending = rows.Where(f => f.AmountDue > f.AmountPaid).ToList();
        if (Has(q, "list", "who", "which", "student", "kar", "kader"))
            return pending.Count == 0 ? "There are no pending fee records." : string.Join("\n", pending.Take(30).Select(f => $"{f.Student?.FullName ?? "Unknown student"} ({f.Student?.RollNumber ?? "N/A"}) — {Math.Max(0, f.AmountDue-f.AmountPaid):N0} BDT — {f.MonthYear}"));
        return $"Fee collected: {rows.Sum(f => f.AmountPaid):N0} BDT\nPending due: {pending.Sum(f => Math.Max(0, f.AmountDue-f.AmountPaid)):N0} BDT\nPending records: {pending.Count}";
    }

    private async Task<string> AttendanceSummary(string q)
    {
        var rows = await _db.Attendances.AsNoTracking().Include(a => a.Student).OrderByDescending(a => a.Date).ToListAsync();
        if (!rows.Any()) return "No attendance records were found in the database.";
        var filtered = Has(q, "absent", "anuposthit") ? rows.Where(a => !a.IsPresent).Take(20).ToList() : rows.Take(20).ToList();
        if (Has(q, "absent", "anuposthit")) return filtered.Count == 0 ? "No absent records were found." : string.Join("\n", filtered.Select(a => $"{a.Student?.FullName ?? "Unknown"} ({a.Student?.RollNumber ?? "N/A"}) — {a.Date:dd MMM yyyy}"));
        var present = rows.Count(a => a.IsPresent);
        return $"Attendance rate: {(double)present/rows.Count:P1}\nPresent records: {present}\nTotal records: {rows.Count}";
    }

    private async Task<string> ExamSummary(string q)
    {
        var limitMatch = Regex.Match(q, @"\btop\s+(\d{1,2})\b", RegexOptions.IgnoreCase);
        var limit = limitMatch.Success && int.TryParse(limitMatch.Groups[1].Value, out var requested) ? Math.Clamp(requested, 1, 20) : 10;
        var rows = await _db.ExamResults.AsNoTracking().Include(e => e.Student).OrderByDescending(e => e.Percentage).Take(limit).ToListAsync();
        if (!rows.Any()) return "No exam results were found in the database.";
        return string.Join("\n", rows.Select((e, i) => $"{i+1}. {e.Student?.FullName ?? "Unknown"} ({e.Student?.RollNumber ?? "N/A"}) — {e.Subject}: {e.MarksObtained}/{e.TotalMarks} ({e.Percentage:N1}%)"));
    }

    private async Task<string> BatchSummary(string q)
    {
        var rows = await _db.CourseBatches.AsNoTracking().Include(b => b.Teacher).Include(b => b.Students).OrderBy(b => b.BatchName).ToListAsync();
        return rows.Count == 0 ? "No batches were found in the database." : string.Join("\n", rows.Select(b => $"{b.BatchName} — {b.Subject} — {b.Schedule} — {b.Students.Count}/{b.MaxCapacity} students — Teacher: {b.Teacher?.FullName ?? "Not assigned"}"));
    }

    private async Task<string> TeacherSummary(string q)
    {
        var rows = await _db.Teachers.AsNoTracking().OrderBy(t => t.FullName).ToListAsync();
        if (rows.Count == 0) return "No teachers were found in the database.";
        if (Has(q, "salary", "payroll")) return $"Total monthly salary: {rows.Sum(t => t.MonthlySalary):N0} BDT\n" + string.Join("\n", rows.Select(t => $"{t.FullName} — {t.MonthlySalary:N0} BDT/month"));
        return string.Join("\n", rows.Select(t => $"{t.FullName} — {t.SubjectSpecialty}"));
    }

    private async Task<string> Overview()
    {
        var students = await _db.Students.CountAsync();
        var active = await _db.Students.CountAsync(s => s.Status == "Active");
        var batches = await _db.CourseBatches.CountAsync();
        var teachers = await _db.Teachers.CountAsync();
        var paid = await _db.FeePayments.SumAsync(f => (decimal?)f.AmountPaid) ?? 0;
        var due = await _db.FeePayments.SumAsync(f => (decimal?)(f.AmountDue-f.AmountPaid)) ?? 0;
        return $"Students: {students} ({active} active)\nBatches: {batches}\nTeachers: {teachers}\nFees collected: {paid:N0} BDT\nPending due: {Math.Max(0,due):N0} BDT";
    }

    private static bool Has(string text, params string[] terms) => terms.Any(t => Regex.IsMatch(text, $@"(?<![\p{{L}}\p{{N}}]){Regex.Escape(t)}(?![\p{{L}}\p{{N}}])", RegexOptions.IgnoreCase));
    private static string Normalize(string value) => Regex.Replace(value.Trim().ToLowerInvariant(), @"\s+", " ");
}
