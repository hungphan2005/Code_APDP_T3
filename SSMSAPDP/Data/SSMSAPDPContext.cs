using Microsoft.EntityFrameworkCore;
using SSMSAPDP.Models;

namespace SSMSAPDP.Data
{
    public class SSMSAPDPContext : DbContext
    {
        public SSMSAPDPContext(DbContextOptions<SSMSAPDPContext> options) : base(options) { }

        public DbSet<User> User { get; set; }
        public DbSet<Student> Student { get; set; }
        public DbSet<Teacher> Teacher { get; set; }
        public DbSet<Course> Course { get; set; }
        public DbSet<Schedule> Schedule { get; set; }
        public DbSet<Enrollment> Enrollment { get; set; }
        public DbSet<Grade> Grade { get; set; }
        public DbSet<Tuition> Tuition { get; set; }
        public DbSet<Feedback> Feedback { get; set; }
        public DbSet<OnlineService> OnlineService { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Feedback>()
                .HasOne(f => f.Target)
                .WithMany()
                .HasForeignKey(f => f.TargetId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Grade>()
                .HasOne(g => g.Course)
                .WithMany(c => c.Grades)
                .HasForeignKey(g => g.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Tuition>()
                .HasOne(t => t.Course)
                .WithMany()
                .HasForeignKey(t => t.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}