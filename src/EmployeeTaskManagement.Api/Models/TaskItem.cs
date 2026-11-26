using System.ComponentModel.DataAnnotations;
namespace EmployeeTaskManagement.Api.Models;
public enum TaskStatus { Pending, InProgress, Completed }
public class TaskItem
{
    public int Id { get; set; }
    [Required, StringLength(150, MinimumLength=3)] public string Title { get; set; } = "";
    [StringLength(1000)] public string? Description { get; set; }
    public TaskStatus Status { get; set; } = TaskStatus.Pending;
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
