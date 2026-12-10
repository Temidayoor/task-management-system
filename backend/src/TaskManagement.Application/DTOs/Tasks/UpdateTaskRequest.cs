using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.DTOs.Tasks;

public record UpdateTaskRequest(
    string Title,
    string? Description,
    DateTimeOffset DueDateUtc,
    TaskPriority Priority,
    TaskItemStatus Status,
    byte[] RowVersion);
