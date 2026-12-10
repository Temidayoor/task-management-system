using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Entities;

public class TaskItem
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DateTimeOffset DueDateUtc { get; private set; }
    public TaskPriority Priority { get; private set; }
    public TaskItemStatus Status { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public bool IsOverdue => Status != TaskItemStatus.Completed && DueDateUtc < DateTimeOffset.UtcNow;

    private TaskItem()
    {
    }

    public static TaskItem Create(Guid userId, string title, string? description, DateTimeOffset dueDateUtc, TaskPriority priority)
    {
        ValidateTitle(title);
        ValidateDescription(description);

        if (dueDateUtc < DateTimeOffset.UtcNow)
        {
            throw new DomainValidationException("Due date cannot be in the past.");
        }

        var now = DateTimeOffset.UtcNow;

        return new TaskItem
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = title.Trim(),
            Description = description,
            DueDateUtc = dueDateUtc,
            Priority = priority,
            Status = TaskItemStatus.Pending,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
    }

    public void UpdateDetails(string title, string? description, DateTimeOffset dueDateUtc, TaskPriority priority, TaskItemStatus status)
    {
        ValidateTitle(title);
        ValidateDescription(description);

        Title = title.Trim();
        Description = description;
        DueDateUtc = dueDateUtc;
        Priority = priority;
        Status = status;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Length > 200)
        {
            throw new DomainValidationException("Title is required and must be at most 200 characters.");
        }
    }

    private static void ValidateDescription(string? description)
    {
        if (description is not null && description.Length > 2000)
        {
            throw new DomainValidationException("Description must be at most 2000 characters.");
        }
    }
}
