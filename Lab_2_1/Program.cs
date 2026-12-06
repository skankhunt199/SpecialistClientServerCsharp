using Lab_2_1.Data;
using Lab_2_1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Lab_2_1
{
    internal class Program
    {
        internal static IConfigurationRoot Config { get; } = new ConfigurationBuilder()
            .SetBasePath(Environment.CurrentDirectory)
            .AddJsonFile("appsettings.json")
            .Build();

        static void Main(string[] args)
        {            
            CreateDb();
            AddCourses();
            PrintCourses();
        }

        private static void CreateDb()
        {
            using var context = new AppDbContext();
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
        }

        private static void AddCourses()
        {
            using var context = new AppDbContext();
            context.Courses.AddRange(
                new Course { Title = "C# Basics", Duration = 30, Description = "Learn the basics of C# programming." },
                new Course { Title = "ASP.NET Core", Duration = 45, Description = "Build web applications using ASP.NET Core." },
                new Course { Title = "Entity Framework Core", Duration = 40, Description = "Learn how to use Entity Framework Core for data access." }
                );
            context.SaveChanges();
        }

        private static void PrintCourses()
        {
            using var context = new AppDbContext();
            var courses = context.Courses.ToList();
            foreach (var course in courses)
            {
                Console.WriteLine($"Id: {course.Id}, Title: {course.Title}, Duration: {course.Duration}, Description: {course.Description}");
            }
        }
    }
}
