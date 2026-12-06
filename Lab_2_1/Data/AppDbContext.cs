using Lab_2_1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Diagnostics;

namespace Lab_2_1.Data
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Course> Courses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {            
            var connStr = Program.Config.GetConnectionString("DefaultConnection");
            optionsBuilder.UseSqlServer(connStr);
            optionsBuilder.LogTo(s => Debug.WriteLine(s));
        }
    }
}
