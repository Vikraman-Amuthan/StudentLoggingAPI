
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File(
        "logs/student-api-.txt",
        rollingInterval: RollingInterval.Day
    )
    .CreateLogger();

// Register Serilog
builder.Host.UseSerilog();

// Register services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// HTTPS redirection
app.UseHttpsRedirection();

app.UseAuthorization();

// Map controller endpoints
app.MapControllers();

// Default welcome endpoint
app.MapGet("/", () => "Student Logging API is Running!");

// Application startup
try
{
    Log.Information("Student Logging API Started Successfully");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Student Logging API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
