using Microsoft.EntityFrameworkCore;
using Student_System.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Resources;
using System.Text;

namespace Student_System.Data
{
    internal class ApplicationDbContext :DbContext
    {
        public DbSet<Courses> courses { get; set; }
        public DbSet<Students> Students { get; set; }
        public DbSet<Resources> resources { get; set; }
        public DbSet<Homework> Homeworks { get; set; }
        public DbSet<StudentCourses> studentCourses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS04;Initial Catalog=Student_system;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---- Seed Students ----
            modelBuilder.Entity<Students>().HasData(
                new Students { StudentId = 1, Name = "Amin", RegisteredOn = new DateTime(2026, 3, 18)  },
                new Students { StudentId = 2, Name = "Ali", RegisteredOn = new DateTime(2026, 1, 10)  },
                new Students { StudentId = 3, Name = "Sara", RegisteredOn = new DateTime(2026, 2, 28)  }
            );

            // ---- Seed Courses ----
            modelBuilder.Entity<Courses>().HasData(
                new Courses { CourseId = 1, Name = "C# Basics", StartDate = new DateTime(2026, 3, 18), EndDate = new DateTime(2026, 5, 18), Price = 500 },
                new Courses { CourseId = 2, Name = "ASP.NET Core", StartDate = new DateTime(2026, 3, 15), EndDate = new DateTime(2026, 7, 18), Price = 900 }
            );

            // ---- Seed StudentCourses (Many-to-Many) ----
            modelBuilder.Entity<StudentCourses>().HasData(
                new StudentCourses { StudentId = 1, CourseId = 1 },
                new StudentCourses { StudentId = 1, CourseId = 2 },
                new StudentCourses { StudentId = 2, CourseId = 1 }
            );

            // ---- Seed Resources ----
            modelBuilder.Entity<Resources>().HasData(
                new Resources { ResourceId = 1, Name = "C# Video Tutorial", Url = "http://example.com/video1", ResourceType = ResourceType.Video, CourseId = 1 },
                new Resources { ResourceId = 2, Name = "ASP.NET Docs", Url = "http://example.com/docs1", ResourceType = ResourceType.Document, CourseId = 2 }
            );

            // ---- Seed Homework ----
            modelBuilder.Entity<Homework>().HasData(
                new Homework { HomeworkId = 1, Content = "Homework1.pdf", ContentType = ContentType.Pdf, SubmissionTime = new DateTime(2026, 3, 18, 10, 0, 0), StudentId = 1, CourseId = 1 },
                new Homework { HomeworkId = 2, Content = "Project.zip", ContentType = ContentType.Zip, SubmissionTime = new DateTime(2026, 3, 19, 14, 0, 0), StudentId = 1, CourseId = 2 },
                new Homework { HomeworkId = 3, Content = "Homework2.pdf", ContentType = ContentType.Pdf, SubmissionTime = new DateTime(2026, 3, 18, 12, 0, 0), StudentId = 2, CourseId = 1 }
);
        }
    }
}
