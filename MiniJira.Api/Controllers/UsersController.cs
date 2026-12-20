using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace MiniJira.Api.Controllers;

[Controller]
[Route("api/users")]
public class UsersController :ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IValidator<CreateUserRequest> _createValidator;
    
    public UsersController(IUserRepository userRepository, IValidator<CreateUserRequest> createValidator)
    {
        ArgumentNullException.ThrowIfNull(userRepository);
        ArgumentNullException.ThrowIfNull(createValidator);
        _createValidator = createValidator;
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
        await _createValidator.ValidateAndThrowAsync(request, ct);
            var user = new User(request.Name, request.Email);
            if (await _userRepository.ExistsByEmailAsync(request.Email, ct))
            {
                throw new InvalidOperationException("User with this email already exists");
            }
            await _userRepository.AddAsync(user, ct);
    
            var response = UserResponse.FromEntity(user);
            return Created($"/api/users/{response.Id}", response);
    }
}