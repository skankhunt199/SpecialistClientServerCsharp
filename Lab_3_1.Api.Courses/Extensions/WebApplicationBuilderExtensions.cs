using Lab_3_1.Api.Courses.Data;
using Lab_3_1.Api.Courses.Services;
using Microsoft.EntityFrameworkCore;

namespace Lab_3_1.Api.Courses.Extensions
{
    public static class WebApplicationBuilderExtensions
    {
        public static WebApplicationBuilder ConfigureAppDbContext(this WebApplicationBuilder builder)
        {
            var connString = builder.Configuration.GetConnectionString("DefaultConnection");
            builder.Services.AddDbContextFactory<AppDbContext>(options => options.UseSqlServer(connString));
            return builder;
        }
        public static WebApplicationBuilder RegisterServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<CoursesService>();
            builder.Services.AddScoped<TeachersService>();
            builder.Services.AddScoped<StudentsService>();
            return builder;
        }
    }
}