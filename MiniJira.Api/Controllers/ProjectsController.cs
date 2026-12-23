using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MiniJira.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectRepository _projectRepository;
    private readonly IValidator<CreateProjectRequest> _createValidator;
    
    public ProjectsController(IProjectRepository projectRepository, IValidator<CreateProjectRequest> createValidator)
    {
        ArgumentNullException.ThrowIfNull(projectRepository);
        ArgumentNullException.ThrowIfNull(createValidator);
        _createValidator = createValidator;
        _projectRepository = projectRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProjectResponse>>> GetAll(CancellationToken ct = default)
    {
        var projects = await _projectRepository.GetAllAsync(ct);
        var response = projects.Select(ProjectResponse.FromEntity).ToList();
        return Ok(response);
    }

    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProjectRequest request, CancellationToken ct = default)
    {
        await _createValidator.ValidateAndThrowAsync(request, ct);
            var project = new Project(request.Name, request.Description);
            await _projectRepository.AddAsync(project, ct);
            
            var response = ProjectResponse.FromEntity(project);
            return Created($"/api/projects/{response.Id}", response);
    }
}