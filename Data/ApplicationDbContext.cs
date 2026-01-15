using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EduConnectOrigin.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace EduConnectOrigin.Data
{
    // أضفنا علامات الاستفهام لمنع تحذيرات الـ Nullable
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        public DbSet<School> Schools { get; set; } = default!;
        public DbSet<Student> Students { get; set; } = default!;
        public DbSet<Complaint> Complaints { get; set; } = default!;
        public DbSet<ComplaintCategory> ComplaintCategories { get; set; } = default!;
        public DbSet<Attachment> Attachments { get; set; } = default!;
        public DbSet<Notification> Notifications { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Complaint>()
                .HasOne(c => c.School)
                .WithMany(s => s.Complaints)
                .HasForeignKey(c => c.SchoolId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Complaint>()
                .HasOne(c => c.Student)
                .WithMany(s => s.Complaints)
                .HasForeignKey(c => c.StudentId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}