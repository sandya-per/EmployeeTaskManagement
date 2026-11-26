using EmployeeTaskManagement.Api.Controllers;
using EmployeeTaskManagement.Api.Data;
using EmployeeTaskManagement.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;
namespace EmployeeTaskManagement.Tests;
public class TaskWorkflowTests
{
    private static AppDbContext Db()
    {
        var options=new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var db=new AppDbContext(options); db.Employees.Add(new Employee {Id=1,Name="Test Employee",Email="test@example.com"}); db.SaveChanges(); return db;
    }
    [Fact] public async Task CreateTask_ReturnsCreated_WhenEmployeeExists()
    {
        using var db=Db(); var controller=new TasksController(db);
        var result=await controller.Create(new TaskRequest("Prepare report","Quarterly report",1));
        Assert.IsType<CreatedAtActionResult>(result);
        Assert.Single(db.Tasks);
    }
    [Fact] public async Task CreateTask_RejectsUnknownEmployee()
    {
        using var db=Db(); var controller=new TasksController(db);
        var result=await controller.Create(new TaskRequest("Prepare report",null,999));
        Assert.IsType<BadRequestObjectResult>(result);
    }
    [Fact] public async Task CompletedTask_CannotBeReassigned()
    {
        using var db=Db(); db.Tasks.Add(new TaskItem {Title="Done task",EmployeeId=1,Status=TaskStatus.Completed}); await db.SaveChangesAsync();
        db.Employees.Add(new Employee {Id=2,Name="Other",Email="other@example.com"}); await db.SaveChangesAsync();
        var controller=new TasksController(db);
        var result=await controller.Update(1,new TaskRequest("Done task",null,2));
        Assert.IsType<ConflictObjectResult>(result);
    }
    [Fact] public async Task StatusMustFollowWorkflow()
    {
        using var db=Db(); db.Tasks.Add(new TaskItem {Title="Work item",EmployeeId=1}); await db.SaveChangesAsync();
        var controller=new TasksController(db);
        var invalid=await controller.UpdateStatus(1,new StatusRequest(TaskStatus.Completed));
        Assert.IsType<ConflictObjectResult>(invalid);
        var valid=await controller.UpdateStatus(1,new StatusRequest(TaskStatus.InProgress));
        Assert.IsType<NoContentResult>(valid);
    }
}
