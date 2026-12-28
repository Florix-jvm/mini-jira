using MiniJira.Api;

namespace MiniJira.Tests.Domain;

public class WorkItemTests
{
    [Fact]
    public void Constructor_WithValidData_SetsPropertiesCorrectly()
    {
        var projectID = Guid.NewGuid();
        var assigneeID = Guid.NewGuid();
        
        var item = new WorkItem("Fix bug", TaskPriority.High, projectID, assigneeID);
        
        Assert.NotEqual(Guid.Empty, item.Id);
        Assert.Equal("Fix bug", item.Title);
        Assert.Equal(TaskPriority.High, item.Priority);
        Assert.Equal(projectID, item.ProjectId);
        Assert.Equal(assigneeID, item.AssigneeId);
        Assert.False(item.IsDone);
        Assert.Equal(DateTimeKind.Utc, item.CreatedAt.Kind);
    }

    [Theory]
    [InlineData("")]
    [InlineData("    ")]
    public void Constructor_WithNullOrWhiteSpeceTitle_ThrowsArgumentException(string invalidTitle)
    {
        Assert.Throws<ArgumentException>(() => new WorkItem(invalidTitle, TaskPriority.High, Guid.NewGuid()));
    }

    [Fact]
    public void Constructor_WithEmptyProjectId_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new WorkItem("valid Title", TaskPriority.Medium, Guid.Empty));
    }
    
    [Fact]
    public void Constructor_WithEmptyAssigneeId_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new WorkItem("Valid title", TaskPriority.Low, Guid.NewGuid(), Guid.Empty));
    }

    [Fact]
    public void MarkAsDone_WhenActive_SetsIsDoneTrue()
    {
        var item = new WorkItem("Task", TaskPriority.Low, Guid.NewGuid());

        item.MarkAsDone();

        Assert.True(item.IsDone);
    }

    [Fact]
    public void MarkAsDone_WhenAlreadyDone_ThrowsInvalidOperationException()
    {
        var item = new WorkItem("Task", TaskPriority.Low, Guid.NewGuid());
        item.MarkAsDone();

        Assert.Throws<InvalidOperationException>(() => item.MarkAsDone());
    }
}