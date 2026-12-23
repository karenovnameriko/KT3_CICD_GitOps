var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    Application = "Kt3Demo.Api",
    Message = "CI/CD pipeline is working"
}));

app.MapGet("/health", () => Results.Ok(new
{
    Status = "Healthy"
}));

app.MapGet("/api/info", () => Results.Ok(new
{
    Name = "KT3 Demo API",
    Version = "1.0.0",
    Environment = app.Environment.EnvironmentName
}));

app.Run();

public partial class Program;
