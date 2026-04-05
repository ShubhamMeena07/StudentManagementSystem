using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>(e =>
            {
                e.HasKey(s => s.Id);
                e.Property(s => s.Name).IsRequired().HasMaxLength(100);
                e.Property(s => s.Email).IsRequired().HasMaxLength(150);
                e.HasIndex(s => s.Email).IsUnique();
                e.Property(s => s.Course).IsRequired().HasMaxLength(100);
                e.Property(s => s.CreatedDate).HasDefaultValueSql("GETUTCDATE()");
            });
        }
    }
}