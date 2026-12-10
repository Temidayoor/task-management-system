using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Exceptions;
using Xunit;

namespace TaskManagement.UnitTests.Domain;

public class TaskItemTests
{
    [Fact]
    public void Create_WithPastDueDate_ThrowsDomainValidationException()
    {
        var userId = Guid.NewGuid();
        var pastDate = DateTimeOffset.UtcNow.AddDays(-1);

        Assert.Throws<DomainValidationException>(() =>
            TaskItem.Create(userId, "Title", null, pastDate, TaskPriority.Low));
    }

    [Fact]
    public void Create_WithValidData_SetsPendingStatus()
    {
        var userId = Guid.NewGuid();
        var dueDate = DateTimeOffset.UtcNow.AddDays(1);

        var task = TaskItem.Create(userId, "Title", "Description", dueDate, TaskPriority.High);

        Assert.Equal(TaskItemStatus.Pending, task.Status);
        Assert.Equal(userId, task.UserId);
        Assert.False(task.IsOverdue);
    }

    [Fact]
    public void Create_WithEmptyTitle_ThrowsDomainValidationException()
    {
        var dueDate = DateTimeOffset.UtcNow.AddDays(1);

        Assert.Throws<DomainValidationException>(() =>
            TaskItem.Create(Guid.NewGuid(), " ", null, dueDate, TaskPriority.Low));
    }

    [Fact]
    public void UpdateDetails_AllowsPastDueDate()
    {
        var task = TaskItem.Create(Guid.NewGuid(), "Title", null, DateTimeOffset.UtcNow.AddDays(1), TaskPriority.Low);
        var pastDate = DateTimeOffset.UtcNow.AddDays(-1);

        task.UpdateDetails("Updated title", null, pastDate, TaskPriority.Medium, TaskItemStatus.InProgress);

        Assert.Equal("Updated title", task.Title);
        Assert.Equal(pastDate, task.DueDateUtc);
    }

    [Fact]
    public void IsOverdue_WhenPastDueAndNotCompleted_ReturnsTrue()
    {
        var task = TaskItem.Create(Guid.NewGuid(), "Title", null, DateTimeOffset.UtcNow.AddMinutes(1), TaskPriority.Low);
        task.UpdateDetails(task.Title, task.Description, DateTimeOffset.UtcNow.AddDays(-1), task.Priority, TaskItemStatus.InProgress);

        Assert.True(task.IsOverdue);
    }

    [Fact]
    public void IsOverdue_WhenCompleted_ReturnsFalseEvenIfPastDue()
    {
        var task = TaskItem.Create(Guid.NewGuid(), "Title", null, DateTimeOffset.UtcNow.AddMinutes(1), TaskPriority.Low);
        task.UpdateDetails(task.Title, task.Description, DateTimeOffset.UtcNow.AddDays(-1), task.Priority, TaskItemStatus.Completed);

        Assert.False(task.IsOverdue);
    }
}
