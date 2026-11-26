
using EmployeeTaskManagement.Api.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Configure controllers and JSON enum conversion
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter()));

// Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure SQLite database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("Default")
        ?? "Data Source=employee-tasks.db"));

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure HTTP request pipeline
app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

// Create database and insert sample employees
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    db.Database.EnsureCreated();

    if (!db.Employees.Any())
    {
        db.Employees.AddRange(
            new EmployeeTaskManagement.Api.Models.Employee
            {
                Name = "Alex Morgan",
                Email = "alex@example.com"
            },
            new EmployeeTaskManagement.Api.Models.Employee
            {
                Name = "Sam Taylor",
                Email = "sam@example.com"
            },
             new EmployeeTaskManagement.Api.Models.Employee
            {
                Name = "Sandya",
                Email = "Sandhya@example.com"
            }
        );

        db.SaveChanges();
    }
}

// Start application
app.Run();

public partial class Program { }
