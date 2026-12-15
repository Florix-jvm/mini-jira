using Microsoft.AspNetCore.Mvc;

namespace MiniJira.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public class TaskController : ControllerBase
{
    private readonly TaskService _taskService;
    
    public TaskController(TaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TaskResponse>>> GetAll(CancellationToken ct)
    {
        var tasks = await _taskService.GetAllAsync(ct);
        return Ok(tasks);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IReadOnlyList<TaskResponse>>> GetAllActive(CancellationToken ct)
    {
        var tasks = await _taskService.GetActiveByPriorityAsync(ct);
        return Ok(tasks);
    }

    [HttpGet("stats")]
    public async Task<ActionResult<TaskStats>> GetStats(CancellationToken ct)
    {
        var stats = await _taskService.GetStatsAsync(ct);
        return Ok(stats);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TaskResponse>> GetById(Guid id, CancellationToken ct)
    {
        var task = await _taskService.GetByIdAsync(id, ct);
        if (task == null)
            return NotFound();
        return Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<TaskResponse>> CreateTask([FromBody] CreateTaskRequest request, CancellationToken ct)
    {
        try
        {
            var created = await _taskService.AddTaskAsync(request.Title, request.Priority, request.ProjectId, request.AssigneeId, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    [HttpPatch("{id:guid}/complete")]
    public async Task<IActionResult> CompleteTask(Guid id, CancellationToken ct)
    {
        try
        {
            await _taskService.CompleteTaskAsync(id, ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteTask(Guid id, CancellationToken ct)
    {
        var result = await _taskService.RemoveTaskAsync(id, ct);
        if (result)
        {
            return NoContent();
        }
        return NotFound();
    }
    

}