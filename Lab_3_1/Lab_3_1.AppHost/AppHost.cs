var builder = DistributedApplication.CreateBuilder(args);

var courses = builder.AddDotnetProject("courses", "../../Lab_3_1.Api.Courses/Lab_3_1.Api.Courses.csproj");

var web = builder.AddDotnetProject("web", "../../Lab_3_1.Web/Lab_3_1.Web.csproj")
    .WithExternalHttpEndpoints()
    .WithReference(courses)
    .WaitFor(courses);

builder.Build().Run();