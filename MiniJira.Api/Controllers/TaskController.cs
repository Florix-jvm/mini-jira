using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;

namespace MiniJira.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/tasks")]
public class TaskController : ControllerBase
{
    private readonly TaskService _taskService;
    private readonly IValidator<CreateTaskRequest> _createValidator;
    private readonly IValidator<TaskQuery> _queryValidator;
    
    public TaskController(TaskService taskService, IValidator<CreateTaskRequest> createValidator, IValidator<TaskQuery> queryValidator)
    {
        ArgumentNullException.ThrowIfNull(taskService);
        ArgumentNullException.ThrowIfNull(createValidator);
        ArgumentNullException.ThrowIfNull(queryValidator);
        _queryValidator = queryValidator;
        _createValidator = createValidator;
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<TaskResponse>>> GetAll([FromQuery] TaskQuery query, CancellationToken ct)
    {
        await _queryValidator.ValidateAndThrowAsync(query, ct);
        var result = await _taskService.GetPagedAsync(query, ct);
        return Ok(result);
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
        await _createValidator.ValidateAndThrowAsync(request, ct);
            var created = await _taskService.AddTaskAsync(request.Title, request.Priority, request.ProjectId, request.AssigneeId, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id:guid}/complete")]
    public async Task<IActionResult> CompleteTask(Guid id, CancellationToken ct)
    {
        await _taskService.CompleteTaskAsync(id, User.GetUserId(), User.IsAdmin(), ct);
        return NoContent();
    }

    [Authorize(Roles = nameof(UserRole.Admin))]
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