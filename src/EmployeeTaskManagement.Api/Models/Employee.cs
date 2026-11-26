using System.ComponentModel.DataAnnotations;
namespace EmployeeTaskManagement.Api.Models;
public class Employee
{
    public int Id { get; set; }
    [Required, StringLength(100, MinimumLength=3)] public string Name { get; set; } = "";
    [Required, EmailAddress, StringLength(150)] public string Email { get; set; } = "";
    public List<TaskItem> Tasks { get; set; } = new();
}
