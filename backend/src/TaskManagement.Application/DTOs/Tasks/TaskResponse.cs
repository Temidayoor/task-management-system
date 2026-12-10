using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.DTOs.Tasks;

public record TaskResponse(
    Guid Id,
    string Title,
    string? Description,
    DateTimeOffset DueDateUtc,
    TaskPriority Priority,
    TaskItemStatus Status,
    bool IsOverdue,
    byte[] RowVersion,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc);
