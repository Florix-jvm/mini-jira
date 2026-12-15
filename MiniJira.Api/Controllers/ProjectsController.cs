using Microsoft.AspNetCore.Mvc;

namespace MiniJira.Api.Controllers;

[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectRepository _projectRepository;
    
    public ProjectsController(IProjectRepository projectRepository)
    {
        ArgumentNullException.ThrowIfNull(projectRepository);
        _projectRepository = projectRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProjectResponse>>> GetAll(CancellationToken ct = default)
    {
        var projects = await _projectRepository.GetAllAsync(ct);
        var response = projects.Select(ProjectResponse.FromEntity).ToList();
        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProjectRequest request, CancellationToken ct = default)
    {
        try
        {
            var project = new Project(request.Name, request.Description);
            await _projectRepository.AddAsync(project, ct);
            
            var response = ProjectResponse.FromEntity(project);
            return Created($"/api/projects/{response.Id}", response);
        }
        catch(ArgumentException ex)
        {
            return BadRequest(new {error = ex.Message});
        }
    }
}