using MiniJira.Api;
using NSubstitute;

namespace MiniJira.Tests.Services;

public class TaskServiceTests
{
    private readonly ITaskRepository _taskRepo = Substitute.For<ITaskRepository>();
    private readonly IProjectRepository _projectRepo = Substitute.For<IProjectRepository>();
    private readonly IUserRepository _userRepo = Substitute.For<IUserRepository>();
    private readonly TaskService _sut; 

    public TaskServiceTests()
    {
        _sut = new TaskService(_taskRepo, _userRepo, _projectRepo);
    }

    [Fact]
    public async Task AddTaskAsync_WhenProjectDoesNotExist_ThrowsKeyNotFoundException()
    {
        var projectId = Guid.NewGuid();
        _projectRepo.ExistsAsync(projectId, Arg.Any<CancellationToken>()).Returns(false);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _sut.AddTaskAsync("Fix auth", TaskPriority.High, projectId));

        await _taskRepo.DidNotReceive().AddAsync(Arg.Any<WorkItem>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddTaskAsync_WithInvalidTitle_FailsFastWithoutCallingRepositories()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _sut.AddTaskAsync("   ", TaskPriority.High, Guid.NewGuid()));

        await _projectRepo.DidNotReceive().ExistsAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
        await _taskRepo.DidNotReceive().AddAsync(Arg.Any<WorkItem>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CompleteTaskAsync_WhenTaskNotFound_ThrowsKeyNotFoundException()
    {
        var taskId = Guid.NewGuid();
        _taskRepo.GetByIdAsync(taskId, Arg.Any<CancellationToken>()).Returns((WorkItem?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _sut.CompleteTaskAsync(taskId, Guid.NewGuid(), isAdmin: false));
    }

    [Fact]
    public async Task CompleteTaskAsync_WhenNotAssigneeAndNotAdmin_ThrowsForbiddenException()
    {
        var ownerId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var task = new WorkItem("Secret task", TaskPriority.High, Guid.NewGuid(), ownerId);

        _taskRepo.GetByIdAsync(task.Id, Arg.Any<CancellationToken>()).Returns(task);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _sut.CompleteTaskAsync(task.Id, otherUserId, isAdmin: false));

        Assert.False(task.IsDone);
        await _taskRepo.DidNotReceive().UpdateAsync(Arg.Any<WorkItem>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CompleteTaskAsync_WhenAssignee_CompletesAndUpdatesTask()
    {
        var assigneeId = Guid.NewGuid();
        var task = new WorkItem("My task", TaskPriority.Medium, Guid.NewGuid(), assigneeId);
        _taskRepo.GetByIdAsync(task.Id, Arg.Any<CancellationToken>()).Returns(task);

        await _sut.CompleteTaskAsync(task.Id, assigneeId, isAdmin: false);

        Assert.True(task.IsDone);
        await _taskRepo.Received(1).UpdateAsync(task, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CompleteTaskAsync_WhenAdmin_CompletesOtherUsersTask()
    {
        var ownerId = Guid.NewGuid();
        var adminId = Guid.NewGuid();
        var task = new WorkItem("Other user task", TaskPriority.Low, Guid.NewGuid(), ownerId);
        _taskRepo.GetByIdAsync(task.Id, Arg.Any<CancellationToken>()).Returns(task);

        await _sut.CompleteTaskAsync(task.Id, adminId, isAdmin: true);

        Assert.True(task.IsDone);
        await _taskRepo.Received(1).UpdateAsync(task, Arg.Any<CancellationToken>());
    }
}