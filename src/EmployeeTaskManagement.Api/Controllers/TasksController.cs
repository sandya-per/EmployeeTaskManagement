
using EmployeeTaskManagement.Api.Data;
using EmployeeTaskManagement.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// Fixes TaskStatus ambiguity
using TaskStatus = EmployeeTaskManagement.Api.Models.TaskStatus;

namespace EmployeeTaskManagement.Api.Controllers;

public record TaskRequest(string Title, string? Description, int EmployeeId);
public record StatusRequest(TaskStatus Status);

[ApiController]
[Route("api/[controller]")]
public class TasksController(AppDbContext db) : ControllerBase
{
    // GET: api/tasks
    // Supports search, status filter, employee filter and pagination
    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] string? search,
        [FromQuery] TaskStatus? status,
        [FromQuery] int? employeeId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
        {
            return BadRequest(new
            {
                message = "Page must be positive and pageSize must be between 1 and 100."
            });
        }

        var query = db.Tasks
            .AsNoTracking()
            .Include(t => t.Employee)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(t => t.Title.Contains(search));

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        if (employeeId.HasValue)
            query = query.Where(t => t.EmployeeId == employeeId.Value);

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(t => t.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new
            {
                t.Id,
                t.Title,
                t.Description,
                t.Status,
                t.EmployeeId,
                EmployeeName = t.Employee!.Name,
                t.CreatedAtUtc
            })
            .ToListAsync();

        return Ok(new
        {
            items,
            total,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling(total / (double)pageSize)
        });
    }

    // GET: api/tasks/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await db.Tasks
            .Include(t => t.Employee)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task is null)
            return NotFound(new { message = "Task not found." });

        return Ok(new
        {
            task.Id,
            task.Title,
            task.Description,
            task.Status,
            task.EmployeeId,
            EmployeeName = task.Employee!.Name,
            task.CreatedAtUtc
        });
    }

    // POST: api/tasks
    [HttpPost]
    public async Task<IActionResult> Create(TaskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title) ||
            request.Title.Trim().Length < 3 ||
            request.Title.Length > 150)
        {
            return BadRequest(new
            {
                message = "Title is required and must be between 3 and 150 characters."
            });
        }

        if (!await db.Employees.AnyAsync(e => e.Id == request.EmployeeId))
        {
            return BadRequest(new { message = "Select a valid employee." });
        }

        var task = new TaskItem
        {
            Title = request.Title.Trim(),
            Description = request.Description,
            EmployeeId = request.EmployeeId
        };

        db.Tasks.Add(task);
        await db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = task.Id },
            new
            {
                task.Id,
                task.Title,
                task.Description,
                task.Status,
                task.EmployeeId
            });
    }

    // PUT: api/tasks/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TaskRequest request)
    {
        var task = await db.Tasks.FindAsync(id);

        if (task is null)
            return NotFound(new { message = "Task not found." });

        if (task.Status == TaskStatus.Completed &&
            task.EmployeeId != request.EmployeeId)
        {
            return Conflict(new
            {
                message = "Completed tasks cannot be reassigned."
            });
        }

        if (string.IsNullOrWhiteSpace(request.Title) ||
            request.Title.Trim().Length < 3 ||
            request.Title.Length > 150)
        {
            return BadRequest(new
            {
                message = "Title must be between 3 and 150 characters."
            });
        }

        if (!await db.Employees.AnyAsync(e => e.Id == request.EmployeeId))
        {
            return BadRequest(new { message = "Select a valid employee." });
        }

        task.Title = request.Title.Trim();
        task.Description = request.Description;
        task.EmployeeId = request.EmployeeId;

        await db.SaveChangesAsync();

        return NoContent();
    }

    // PATCH: api/tasks/1/status
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        StatusRequest request)
    {
        var task = await db.Tasks.FindAsync(id);

        if (task is null)
            return NotFound(new { message = "Task not found." });

        if (!Enum.IsDefined(request.Status))
        {
            return BadRequest(new { message = "Invalid task status." });
        }

        if (task.Status == TaskStatus.Completed)
        {
            return Conflict(new
            {
                message = "Completed tasks cannot change status."
            });
        }

        var valid = (task.Status, request.Status) switch
        {
            (TaskStatus.Pending, TaskStatus.InProgress) => true,
            (TaskStatus.InProgress, TaskStatus.Completed) => true,
            _ => false
        };

        if (!valid)
        {
            return Conflict(new
            {
                message = "Allowed workflow: Pending → InProgress → Completed."
            });
        }

        task.Status = request.Status;

        await db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/tasks/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await db.Tasks.FindAsync(id);

        if (task is null)
            return NotFound(new { message = "Task not found." });

        db.Tasks.Remove(task);
        await db.SaveChangesAsync();

        return NoContent();
    }
}
