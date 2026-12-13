using Lab_3_1.Api.Courses.Extensions;

namespace Lab_3_1.Api.Courses;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.ConfigureAppDbContext();

        builder.RegisterServices();

        builder.AddServiceDefaults();

        builder.Services.AddOpenApi();

        builder.Services.AddSwaggerGen();

        builder.Services.AddControllers();

        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddSwaggerGen(options =>
        {
            var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

            if (File.Exists(xmlPath))
                options.IncludeXmlComments(xmlPath);
        });

        var app = builder.Build();

        app.MapDefaultEndpoints();

        app.UseSwagger();

        app.UseSwaggerUI();

        app.MapControllers();

        app.Run();
    }
}
