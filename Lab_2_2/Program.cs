using Lab_2_2.Data;
using Lab_2_2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Lab_2_2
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
            //GreedLoading();
            //ExplicitLoading();
            //LazyLoading();
        }

        private static void CreateDb()
        {
            using var context = new AppDbContext();
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            var courses = context.Courses.ToList();
            context.Teachers.Find(1)!.Courses.AddRange(courses);
            context.Teachers.Find(2)!.Courses.AddRange(courses.GetRange(0, 2));

            for (int i = 1; i <= courses.Count; i++)
                context.Students.Find(i)!.Courses.AddRange(courses.GetRange(0, i));

            context.SaveChanges();
        }

        private static void GreedLoading()
        {
            using var context = new AppDbContext();
            var entities = context.Teachers
                .Include(t => t.Courses)
                .ThenInclude(c => c.Students)
                .OrderByDescending(t => t.Name)
                .ToList();
            PrintEntities(entities);
        }

        private static void ExplicitLoading()
        {
            using var context = new AppDbContext();
            var teachers = context.Teachers
                .OrderByDescending(t => t.Name)
                .ToList();
            foreach (var teacher in teachers)
            {
                context.Entry(teacher).Collection(t => t.Courses).Load();
                foreach (var course in teacher.Courses)                
                    context.Entry(course).Collection(c => c.Students).Load();                
            }            
            PrintEntities(teachers);
        }

        private static void LazyLoading()
        {
            using var context = new AppDbContext();
            var entities = context.Teachers
                .OrderByDescending(t => t.Name)
                .ToList();
            PrintEntities(entities);
        }

        private static void PrintEntities<T>(List<T> listEntities) where T : class
        {             
            foreach (var entity in listEntities)
            {
                switch (entity)
                {
                    case Teacher teacher:
                        Console.WriteLine($"Id: {teacher.Id}, Name: {teacher.Name}");
                        PrintEntities(teacher.Courses);
                        break;
                    case Course course:
                        Console.WriteLine($"\tId: {course.Id}, Title: {course.Title}, Duration: {course.Duration}, Description: {course.Description}");
                        PrintEntities(course.Students);
                        break;
                    case Student student:
                        Console.WriteLine($"\t\tId: {student.Id}, Name: {student.Name}, Age: {student.Age}");
                        break;
                }
            }
        }
    }
}
