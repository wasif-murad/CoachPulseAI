using CoachPulseAI.Models;
using Microsoft.EntityFrameworkCore;

namespace CoachPulseAI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<CourseBatch> CourseBatches => Set<CourseBatch>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<FeePayment> FeePayments => Set<FeePayment>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<ExamResult> ExamResults => Set<ExamResult>();
    public DbSet<AiChatLog> AiChatLogs => Set<AiChatLog>();
    public DbSet<GatewayTransaction> GatewayTransactions => Set<GatewayTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Student>()
            .HasIndex(s => s.RollNumber)
            .IsUnique();

        modelBuilder.Entity<CourseBatch>()
            .HasOne(b => b.Teacher)
            .WithMany(t => t.Batches)
            .HasForeignKey(b => b.TeacherId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Student>()
            .HasOne(s => s.CourseBatch)
            .WithMany(b => b.Students)
            .HasForeignKey(s => s.CourseBatchId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<FeePayment>()
            .HasOne(f => f.Student)
            .WithMany(s => s.FeePayments)
            .HasForeignKey(f => f.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Attendance>()
            .HasOne(a => a.Student)
            .WithMany(s => s.Attendances)
            .HasForeignKey(a => a.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<GatewayTransaction>().HasIndex(t => t.TransactionId).IsUnique();
        modelBuilder.Entity<GatewayTransaction>()
            .HasOne(t => t.FeePayment).WithMany().HasForeignKey(t => t.FeePaymentId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ExamResult>()
            .HasOne(e => e.Student)
            .WithMany(s => s.ExamResults)
            .HasForeignKey(e => e.StudentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
