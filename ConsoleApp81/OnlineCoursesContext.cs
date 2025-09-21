using ConsoleApp81.OnlineCourses;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp81
{
    public class OnlineCoursesContext : DbContext
    {
        public DbSet<Course> Courses { get; set; }

        public DbSet<Teacher> Teachers { get; set; }

        public DbSet<Student> Students { get; set; }

        public DbSet<Review> Reviews { get; set; }

        private readonly string _connectionString = "Server=myServerAddress;Database=OnlineCourses.db;Trusted_Connection=True; TrustServerCertificate=True;";

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(_connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Course>().HasKey(c => c.Id);
            modelBuilder.Entity<Course>().Property(c => c.Name).IsRequired().HasMaxLength(100);

            modelBuilder.Entity<Teacher>().HasKey(t => t.Id);
            modelBuilder.Entity<Teacher>().Property(t => t.FullName).IsRequired().HasMaxLength(100);

            modelBuilder.Entity<Student>().HasKey(s => s.Id);
            modelBuilder.Entity<Student>().Property(s => s.FullName).IsRequired().HasMaxLength(100);

            modelBuilder.Entity<Review>().HasKey(r => r.Id);
            modelBuilder.Entity<Review>().HasKey(r => r.CourseId);
            modelBuilder.Entity<Review>().HasKey(r => r.StudentId);
            modelBuilder.Entity<Review>().Property(r => r.Rating).IsRequired().HasMaxLength(100);
        }
    }
}
