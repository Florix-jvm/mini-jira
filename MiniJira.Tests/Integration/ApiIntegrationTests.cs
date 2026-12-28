using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using MiniJira.Api;

namespace MiniJira.Tests.Integration;

public class ApiIntegrationTests : IClassFixture<MiniJiraWebApplicationFactory>
{
    private readonly MiniJiraWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public ApiIntegrationTests(MiniJiraWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetTasks_WithoutToken_Returns401Unauthorized()
    {
        var response = await _client.GetAsync("/api/tasks");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_WithWeakPassword_Returns400ProblemDetailsWithErrors()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            name = "Alex",
            email = "weak@test.com",
            password = "123"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(400, json.RootElement.GetProperty("status").GetInt32());
        Assert.True(json.RootElement.TryGetProperty("errors", out var errors));
        Assert.True(errors.TryGetProperty("Password", out _));
    }

    [Fact]
    public async Task Register_ThenGetMe_ReturnsCurrentUserFromJwtClaims()
    {
        var auth = await RegisterAsync("Regular User", "me@test.com", "Password123");

        using var authedClient = CreateAuthenticatedClient(auth.AccessToken);
        var meResponse = await authedClient.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.OK, meResponse.StatusCode);

        var me = await meResponse.Content.ReadFromJsonAsync<CurrentUserResponse>(
            MiniJiraWebApplicationFactory.JsonOptions);

        Assert.NotNull(me);
        Assert.Equal(auth.User.Id, me.Id);
        Assert.Equal("me@test.com", me.Email);
        Assert.Equal("User", me.Role);
    }

    [Fact]
    public async Task CreateProject_AsRegularUser_Returns403Forbidden()
    {
        var user = await RegisterAsync("Plain User", "plain@test.com", "Password123");

        using var userClient = CreateAuthenticatedClient(user.AccessToken);
        var response = await userClient.PostAsJsonAsync("/api/projects", new
        {
            name = "Forbidden Project",
            description = "Should fail with 403"
        });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task FullWorkflow_RolesResourceAuthAndSearch_WorkEndToEnd()
    {
        // 1. Регистрируем трёх пользователей: админа, исполнителя и постороннего
        await RegisterAsync("Admin", "admin@test.com", "Password123");
        var assignee = await RegisterAsync("Assignee", "assignee@test.com", "Password123");
        var outsider = await RegisterAsync("Outsider", "outsider@test.com", "Password123");

        // 2. Выдаём права Admin и заново логинимся за свежим токеном с ролью Admin
        await _factory.PromoteToAdminAsync("admin@test.com");
        var adminAuth = await LoginAsync("admin@test.com", "Password123");

        using var adminClient = CreateAuthenticatedClient(adminAuth.AccessToken);
        using var assigneeClient = CreateAuthenticatedClient(assignee.AccessToken);
        using var outsiderClient = CreateAuthenticatedClient(outsider.AccessToken);

        // 3. Админ создаёт проект
        var projectResponse = await adminClient.PostAsJsonAsync("/api/projects", new
        {
            name = "Backend Core",
            description = "Integration test project"
        });
        Assert.Equal(HttpStatusCode.Created, projectResponse.StatusCode);

        var project = await projectResponse.Content.ReadFromJsonAsync<ProjectResponse>(
            MiniJiraWebApplicationFactory.JsonOptions);
        Assert.NotNull(project);

        // 4. Админ создаёт задачу, назначенную на assignee
        var taskResponse = await adminClient.PostAsJsonAsync("/api/tasks", new
        {
            title = "Configure Integration Tests",
            priority = "High",
            projectId = project.Id,
            assigneeId = assignee.User.Id
        });
        Assert.Equal(HttpStatusCode.Created, taskResponse.StatusCode);

        var createdTask = await taskResponse.Content.ReadFromJsonAsync<TaskResponse>(
            MiniJiraWebApplicationFactory.JsonOptions);
        Assert.NotNull(createdTask);

        // 5. Посторонний пользователь не может завершить чужую задачу (403 Resource Auth)
        var outsiderComplete = await outsiderClient.PatchAsync($"/api/tasks/{createdTask.Id}/complete", null);
        Assert.Equal(HttpStatusCode.Forbidden, outsiderComplete.StatusCode);

        // 6. Исполнитель не может удалить задачу (403 RBAC)
        var userDelete = await assigneeClient.DeleteAsync($"/api/tasks/{createdTask.Id}");
        Assert.Equal(HttpStatusCode.Forbidden, userDelete.StatusCode);

        // 7. Исполнитель может завершить свою задачу (204 No Content)
        var assigneeComplete = await assigneeClient.PatchAsync($"/api/tasks/{createdTask.Id}/complete", null);
        Assert.Equal(HttpStatusCode.NoContent, assigneeComplete.StatusCode);

        // 8. Поиск через EF.Functions.ILike + пагинация (регистронезависимый поиск)
        var searchResponse = await assigneeClient.GetAsync("/api/tasks?search=integration&isDone=true&page=1&pageSize=10");
        Assert.Equal(HttpStatusCode.OK, searchResponse.StatusCode);

        var paged = await searchResponse.Content.ReadFromJsonAsync<PagedResult<TaskResponse>>(
            MiniJiraWebApplicationFactory.JsonOptions);
        Assert.NotNull(paged);
        Assert.Equal(1, paged.TotalCount);
        Assert.Single(paged.Items);
        Assert.True(paged.Items[0].IsDone);

        // 9. Админ может удалить задачу (204 No Content)
        var adminDelete = await adminClient.DeleteAsync($"/api/tasks/{createdTask.Id}");
        Assert.Equal(HttpStatusCode.NoContent, adminDelete.StatusCode);
    }

    private async Task<AuthResponse> RegisterAsync(string name, string email, string password)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new { name, email, password });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>(
            MiniJiraWebApplicationFactory.JsonOptions);
        Assert.NotNull(auth);
        return auth;
    }

    private async Task<AuthResponse> LoginAsync(string email, string password)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new { email, password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>(
            MiniJiraWebApplicationFactory.JsonOptions);
        Assert.NotNull(auth);
        return auth;
    }

    private HttpClient CreateAuthenticatedClient(string accessToken)
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return client;
    }
}