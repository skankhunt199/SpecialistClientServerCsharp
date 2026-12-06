using Lab_2_2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Diagnostics;

namespace Lab_2_2.Data
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Course> Courses { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connStr = Program.Config.GetConnectionString("DefaultConnection");
            optionsBuilder.UseSqlServer(connStr)
                .UseLazyLoadingProxies()
                .LogTo(s => Debug.WriteLine(s));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>()
                .HasData(
                    new Course { Id = 1, Title = "Язык C#", Duration = 40, Description = "Язык C#" },
                    new Course { Id = 2, Title = ".Net Клиент-Сервер", Duration = 40, Description = "Создание клиент-серверных приложений" },
                    new Course { Id = 3, Title = "Паттерны", Duration = 24, Description = "Паттерны ООП" },
                    new Course { Id = 4, Title = "JavaScript", Duration = 24, Description = "Язык JavaScript" }
                );

            modelBuilder.Entity<Teacher>()
                .HasData(
                    new Teacher { Id = 1, Name = "Сергей" },
                    new Teacher { Id = 2, Name = "Фёдор" }
                );

            modelBuilder.Entity<Student>()
                .HasData(
                    new Student { Id = 1, Name = "Анна", Age = 23 },
                    new Student { Id = 2, Name = "Алексей", Age = 32 },
                    new Student { Id = 3, Name = "Андрей", Age = 17 },
                    new Student { Id = 4, Name = "Елена", Age = 28 }
                );
        }
    }
}
