using EmployeeTaskManagement.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace EmployeeTaskManagement.Api.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>().HasIndex(e => e.Email).IsUnique();
        modelBuilder.Entity<TaskItem>().HasOne(t => t.Employee).WithMany(e => e.Tasks).HasForeignKey(t => t.EmployeeId).OnDelete(DeleteBehavior.Restrict);
    }
}
