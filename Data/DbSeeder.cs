using CoachPulseAI.Models;
using Microsoft.EntityFrameworkCore;

namespace CoachPulseAI.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, bool isDevelopment)
    {

        // Seed or repair default login accounts
        if (isDevelopment)
        {
            var admin = await db.AppUsers.FirstOrDefaultAsync(
                u => u.Email.ToLower() == "admin@coachpulse.com");

            if (admin == null)
            {
                admin = new AppUser
                {
                    FullName = "Admin Director",
                    Email = "admin@coachpulse.com",
                    Role = "Admin"
                };
                db.AppUsers.Add(admin);
            }

            admin.PasswordHash = PasswordHelper.HashPassword("admin123");
            admin.Role = "Admin";

            var staff = await db.AppUsers.FirstOrDefaultAsync(
                u => u.Email.ToLower() == "staff@coachpulse.com");

            if (staff == null)
            {
                staff = new AppUser
                {
                    FullName = "Office Coordinator",
                    Email = "staff@coachpulse.com",
                    Role = "Staff"
                };
                db.AppUsers.Add(staff);
            }

            staff.PasswordHash = PasswordHelper.HashPassword("staff123");
            staff.Role = "Staff";

            await db.SaveChangesAsync();
        }
        else if (!await db.AppUsers.AnyAsync())
        {
            var adminPassword =
                Environment.GetEnvironmentVariable("COACHPULSE_ADMIN_PASSWORD");

            var staffPassword =
                Environment.GetEnvironmentVariable("COACHPULSE_STAFF_PASSWORD");

            if (string.IsNullOrWhiteSpace(adminPassword) ||
                adminPassword.Length < 12 ||
                string.IsNullOrWhiteSpace(staffPassword) ||
                staffPassword.Length < 12)
            {
                throw new InvalidOperationException(
                    "Configure secure admin and staff passwords.");
            }

            db.AppUsers.AddRange(
                new AppUser
                {
                    FullName = "Admin Director",
                    Email = "admin@coachpulse.com",
                    PasswordHash = PasswordHelper.HashPassword(adminPassword),
                    Role = "Admin"
                },
                new AppUser
                {
                    FullName = "Office Coordinator",
                    Email = "staff@coachpulse.com",
                    PasswordHash = PasswordHelper.HashPassword(staffPassword),
                    Role = "Staff"
                }
            );

            await db.SaveChangesAsync();
        }


        if (await db.Teachers.AnyAsync()) return;

        // Seed Teachers
        var teachers = new List<Teacher>
        {
            new() { FullName = "Prof. Tanvir Ahmed", SubjectSpecialty = "Physics (HSC)", Phone = "01711-223344", Email = "tanvir@coachpulse.com", MonthlySalary = 35000, JoinedDate = DateTime.Today.AddMonths(-14) },
            new() { FullName = "Nusrat Jahan Mim", SubjectSpecialty = "Higher Mathematics", Phone = "01812-334455", Email = "nusrat@coachpulse.com", MonthlySalary = 32000, JoinedDate = DateTime.Today.AddMonths(-10) },
            new() { FullName = "Mahmudul Hasan", SubjectSpecialty = "ICT & Programming", Phone = "01913-445566", Email = "mahmud@coachpulse.com", MonthlySalary = 30000, JoinedDate = DateTime.Today.AddMonths(-8) },
            new() { FullName = "Farhana Yasmin", SubjectSpecialty = "English & Admission", Phone = "01614-556677", Email = "farhana@coachpulse.com", MonthlySalary = 28000, JoinedDate = DateTime.Today.AddMonths(-6) }
        };
        db.Teachers.AddRange(teachers);
        await db.SaveChangesAsync();

        // Seed Batches
        var batches = new List<CourseBatch>
        {
            new() { BatchName = "HSC-26 Physics Alpha", Subject = "Physics", Schedule = "Sat-Mon-Wed 4:00 PM", MonthlyFee = 2000, MaxCapacity = 35, TeacherId = teachers[0].Id },
            new() { BatchName = "HSC-26 Math Pro", Subject = "Higher Math", Schedule = "Sun-Tue-Thu 5:00 PM", MonthlyFee = 2000, MaxCapacity = 30, TeacherId = teachers[1].Id },
            new() { BatchName = "ICT & C Programming", Subject = "ICT", Schedule = "Sat-Mon-Wed 6:00 PM", MonthlyFee = 1500, MaxCapacity = 40, TeacherId = teachers[2].Id },
            new() { BatchName = "University Admission English", Subject = "English", Schedule = "Fri-Sat 10:00 AM", MonthlyFee = 2500, MaxCapacity = 50, TeacherId = teachers[3].Id }
        };
        db.CourseBatches.AddRange(batches);
        await db.SaveChangesAsync();

        // Seed Students
        var students = new List<Student>
        {
            new() { RollNumber = "CP-1001", FullName = "Rafiqul Islam", Phone = "01710-001122", GuardianPhone = "01710-991122", Email = "rafiq@student.com", CourseBatchId = batches[0].Id, Status = "Active", AdmissionDate = DateTime.Today.AddMonths(-4) },
            new() { RollNumber = "CP-1002", FullName = "Tasnim Tabassum", Phone = "01810-002233", GuardianPhone = "01810-992233", Email = "tasnim@student.com", CourseBatchId = batches[0].Id, Status = "Active", AdmissionDate = DateTime.Today.AddMonths(-4) },
            new() { RollNumber = "CP-1003", FullName = "Sajib Chowdhury", Phone = "01910-003344", GuardianPhone = "01910-993344", Email = "sajib@student.com", CourseBatchId = batches[0].Id, Status = "Active", AdmissionDate = DateTime.Today.AddMonths(-3) },
            new() { RollNumber = "CP-1004", FullName = "Mehedi Hasan", Phone = "01610-004455", GuardianPhone = "01610-994455", Email = "mehedi@student.com", CourseBatchId = batches[1].Id, Status = "Active", AdmissionDate = DateTime.Today.AddMonths(-3) },
            new() { RollNumber = "CP-1005", FullName = "Jannatul Ferdous", Phone = "01715-005566", GuardianPhone = "01715-995566", Email = "jannat@student.com", CourseBatchId = batches[1].Id, Status = "Active", AdmissionDate = DateTime.Today.AddMonths(-2) },
            new() { RollNumber = "CP-1006", FullName = "Ariful Haque", Phone = "01816-006677", GuardianPhone = "01816-996677", Email = "arif@student.com", CourseBatchId = batches[2].Id, Status = "Active", AdmissionDate = DateTime.Today.AddMonths(-2) },
            new() { RollNumber = "CP-1007", FullName = "Nadia Afrin", Phone = "01917-007788", GuardianPhone = "01917-997788", Email = "nadia@student.com", CourseBatchId = batches[2].Id, Status = "Active", AdmissionDate = DateTime.Today.AddMonths(-2) },
            new() { RollNumber = "CP-1008", FullName = "Kamrul Hasan", Phone = "01718-008899", GuardianPhone = "01718-998899", Email = "kamrul@student.com", CourseBatchId = batches[3].Id, Status = "Active", AdmissionDate = DateTime.Today.AddMonths(-1) },
            new() { RollNumber = "CP-1009", FullName = "Sumaiya Akter", Phone = "01819-009900", GuardianPhone = "01819-999900", Email = "sumaiya@student.com", CourseBatchId = batches[3].Id, Status = "Active", AdmissionDate = DateTime.Today.AddMonths(-1) },
            new() { RollNumber = "CP-1010", FullName = "Fahim Shahriar", Phone = "01611-112233", GuardianPhone = "01611-882233", Email = "fahim@student.com", CourseBatchId = batches[1].Id, Status = "Inactive", AdmissionDate = DateTime.Today.AddMonths(-5) }
        };
        db.Students.AddRange(students);
        await db.SaveChangesAsync();

        var currentMonth = DateTime.Now.ToString("MMMM yyyy");

        // Seed Fee Payments
        var fees = new List<FeePayment>
        {
            new() { StudentId = students[0].Id, MonthYear = currentMonth, AmountDue = 2000, AmountPaid = 2000, Status = "Paid", PaymentDate = DateTime.Today.AddDays(-5), Remarks = "Paid via bKash" },
            new() { StudentId = students[1].Id, MonthYear = currentMonth, AmountDue = 2000, AmountPaid = 2000, Status = "Paid", PaymentDate = DateTime.Today.AddDays(-4), Remarks = "Cash" },
            new() { StudentId = students[2].Id, MonthYear = currentMonth, AmountDue = 2000, AmountPaid = 1000, Status = "Partial", PaymentDate = DateTime.Today.AddDays(-3), Remarks = "1000 BDT due" },
            new() { StudentId = students[3].Id, MonthYear = currentMonth, AmountDue = 2000, AmountPaid = 0, Status = "Unpaid", PaymentDate = DateTime.Today, Remarks = "Reminder sent" },
            new() { StudentId = students[4].Id, MonthYear = currentMonth, AmountDue = 2000, AmountPaid = 2000, Status = "Paid", PaymentDate = DateTime.Today.AddDays(-2), Remarks = "Cash" },
            new() { StudentId = students[5].Id, MonthYear = currentMonth, AmountDue = 1500, AmountPaid = 1500, Status = "Paid", PaymentDate = DateTime.Today.AddDays(-6), Remarks = "Nagad" },
            new() { StudentId = students[6].Id, MonthYear = currentMonth, AmountDue = 1500, AmountPaid = 0, Status = "Unpaid", PaymentDate = DateTime.Today, Remarks = "Pending" },
            new() { StudentId = students[7].Id, MonthYear = currentMonth, AmountDue = 2500, AmountPaid = 1500, Status = "Partial", PaymentDate = DateTime.Today.AddDays(-1), Remarks = "1000 BDT remaining" },
            new() { StudentId = students[8].Id, MonthYear = currentMonth, AmountDue = 2500, AmountPaid = 2500, Status = "Paid", PaymentDate = DateTime.Today.AddDays(-2), Remarks = "Cash" }
        };
        db.FeePayments.AddRange(fees);

        // Seed Attendances (last 3 days)
        var attendances = new List<Attendance>();
        for (int dayOffset = 1; dayOffset <= 3; dayOffset++)
        {
            var date = DateTime.Today.AddDays(-dayOffset);
            for (int i = 0; i < 9; i++)
            {
                bool present = !((i == 2 && dayOffset == 1) || (i == 6 && dayOffset <= 2));
                attendances.Add(new Attendance
                {
                    StudentId = students[i].Id,
                    CourseBatchId = students[i].CourseBatchId ?? batches[0].Id,
                    Date = date,
                    IsPresent = present,
                    Remarks = present ? "" : "Absent without notice"
                });
            }
        }
        db.Attendances.AddRange(attendances);

        // Seed Exam Results
        var results = new List<ExamResult>
        {
            new() { StudentId = students[0].Id, ExamName = "Monthly Model Test 01", Subject = "Physics", MarksObtained = 88, TotalMarks = 100, ExamDate = DateTime.Today.AddDays(-7) },
            new() { StudentId = students[1].Id, ExamName = "Monthly Model Test 01", Subject = "Physics", MarksObtained = 94, TotalMarks = 100, ExamDate = DateTime.Today.AddDays(-7) },
            new() { StudentId = students[2].Id, ExamName = "Monthly Model Test 01", Subject = "Physics", MarksObtained = 62, TotalMarks = 100, ExamDate = DateTime.Today.AddDays(-7) },
            new() { StudentId = students[3].Id, ExamName = "Calculus Quiz 02", Subject = "Higher Math", MarksObtained = 76, TotalMarks = 100, ExamDate = DateTime.Today.AddDays(-5) },
            new() { StudentId = students[4].Id, ExamName = "Calculus Quiz 02", Subject = "Higher Math", MarksObtained = 91, TotalMarks = 100, ExamDate = DateTime.Today.AddDays(-5) },
            new() { StudentId = students[5].Id, ExamName = "C Programming Lab Test", Subject = "ICT", MarksObtained = 85, TotalMarks = 100, ExamDate = DateTime.Today.AddDays(-4) },
            new() { StudentId = students[6].Id, ExamName = "C Programming Lab Test", Subject = "ICT", MarksObtained = 48, TotalMarks = 100, ExamDate = DateTime.Today.AddDays(-4) },
            new() { StudentId = students[7].Id, ExamName = "Admission Mock 01", Subject = "English", MarksObtained = 79, TotalMarks = 100, ExamDate = DateTime.Today.AddDays(-3) },
            new() { StudentId = students[8].Id, ExamName = "Admission Mock 01", Subject = "English", MarksObtained = 92, TotalMarks = 100, ExamDate = DateTime.Today.AddDays(-3) }
        };
        db.ExamResults.AddRange(results);

        await db.SaveChangesAsync();
    }
}
