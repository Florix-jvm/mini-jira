using Microsoft.AspNetCore.Mvc;

namespace MiniJira.Api.Controllers;

[Controller]
[Route("api/users")]
public class UsersController :ControllerBase
{
    private readonly IUserRepository _userRepository;
    
    public UsersController(IUserRepository userRepository)
    {
        ArgumentNullException.ThrowIfNull(userRepository);
        _userRepository = userRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserResponse>>> GetAll(CancellationToken ct = default)
    {
        var users = await _userRepository.GetAllAsync(ct);
        var response = users.Select(UserResponse.FromEntity).ToList();
        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request, CancellationToken ct = default)
    {
        try
        {
            var user = new User(request.Name, request.Email);
            if (await _userRepository.ExistsByEmailAsync(request.Email, ct))
            {
                return Conflict(new {error = "User with this email already exists"});
            }
            await _userRepository.AddAsync(user, ct);
    
            var response = UserResponse.FromEntity(user);
            return Created($"/api/users/{response.Id}", response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new {error = ex.Message});
        }
    }
}