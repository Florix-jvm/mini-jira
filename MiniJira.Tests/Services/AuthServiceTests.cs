using MiniJira.Api;
using NSubstitute;

namespace MiniJira.Tests.Services;

public class AuthServiceTests
{
    private readonly IUserRepository _userRepo = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _passwordHasher = Substitute.For<IPasswordHasher>();
    private readonly IJwtTokenGenerator _jwtGenerator = Substitute.For<IJwtTokenGenerator>();
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _sut = new AuthService(_userRepo, _passwordHasher, _jwtGenerator);
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailAlreadyExists_ThrowsInvalidOperationException()
    {
        var request = new RegisterRequest("Alex", "  Alex@Mail.com  ", "Password123");

        _userRepo.ExistsByEmailAsync("alex@mail.com", Arg.Any<CancellationToken>())
            .Returns(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _sut.RegisterAsync(request));

        _passwordHasher.DidNotReceive().Hash(Arg.Any<string>());
        await _userRepo.DidNotReceive().AddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RegisterAsync_WithValidRequest_HashesPasswordAndAssignsUserRole()
    {
        var request = new RegisterRequest("  Alex  ", "Alex@Mail.com", "Password123");
        var expiresAt = DateTime.UtcNow.AddHours(1);

        _userRepo.ExistsByEmailAsync("alex@mail.com", Arg.Any<CancellationToken>())
            .Returns(false);
        _passwordHasher.Hash("Password123")
            .Returns("hashed_pw");
        _jwtGenerator.Generate(Arg.Any<User>())
            .Returns(("fake.jwt.token", expiresAt));

        var result = await _sut.RegisterAsync(request);

        Assert.Equal("fake.jwt.token", result.AccessToken);
        Assert.Equal(expiresAt, result.ExpiresAtUtc);
        Assert.Equal("Alex", result.User.Name);
        Assert.Equal("alex@mail.com", result.User.Email);
        Assert.Equal(UserRole.User, result.User.Role);

        await _userRepo.Received(1).AddAsync(
            Arg.Is<User>(u =>
                u.Email == "alex@mail.com" &&
                u.PasswordHash == "hashed_pw" &&
                u.Role == UserRole.User),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LoginAsync_WhenUserNotFound_ThrowsUnauthorizedAccessException()
    {
        var request = new LoginRequest("Ghost@Mail.com", "Password123");

        _userRepo.GetByEmailAsync("ghost@mail.com", Arg.Any<CancellationToken>())
            .Returns((User?)null);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _sut.LoginAsync(request));

        _passwordHasher.DidNotReceive().Verify(Arg.Any<string>(), Arg.Any<string>());
        _jwtGenerator.DidNotReceive().Generate(Arg.Any<User>());
    }

    [Fact]
    public async Task LoginAsync_WhenPasswordInvalid_ThrowsUnauthorizedAccessException()
    {
        var user = new User("Alex", "alex@mail.com", "stored_hash", UserRole.User);
        var request = new LoginRequest("alex@mail.com", "WrongPassword");

        _userRepo.GetByEmailAsync("alex@mail.com", Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.Verify("stored_hash", "WrongPassword")
            .Returns(false);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _sut.LoginAsync(request));

        _jwtGenerator.DidNotReceive().Generate(Arg.Any<User>());
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsTokenAndUser()
    {
        var user = new User("Admin", "admin@mail.com", "stored_hash", UserRole.Admin);
        var request = new LoginRequest("  ADMIN@mail.com ", "Secret123");
        var expiresAt = DateTime.UtcNow.AddHours(1);

        _userRepo.GetByEmailAsync("admin@mail.com", Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.Verify("stored_hash", "Secret123")
            .Returns(true);
        _jwtGenerator.Generate(user)
            .Returns(("admin.jwt.token", expiresAt));

        var result = await _sut.LoginAsync(request);

        Assert.Equal("admin.jwt.token", result.AccessToken);
        Assert.Equal(expiresAt, result.ExpiresAtUtc);
        Assert.Equal(user.Id, result.User.Id);
        Assert.Equal("admin@mail.com", result.User.Email);
        Assert.Equal(UserRole.Admin, result.User.Role);
    }
}