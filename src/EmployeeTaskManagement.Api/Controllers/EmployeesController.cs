using EmployeeTaskManagement.Api.Data;
using EmployeeTaskManagement.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace EmployeeTaskManagement.Api.Controllers;
[ApiController, Route("api/[controller]")]
public class EmployeesController(AppDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<object>>> Get() =>
        Ok(await db.Employees.AsNoTracking().OrderBy(e=>e.Name).Select(e=>new {e.Id,e.Name,e.Email}).ToListAsync());

    [HttpPost] public async Task<IActionResult> Create(Employee employee)
    {
        if (await db.Employees.AnyAsync(e=>e.Email==employee.Email)) return Conflict(new {message="An employee with this email already exists."});
        db.Employees.Add(employee); await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new {id=employee.Id}, new {employee.Id,employee.Name,employee.Email});
    }
}
