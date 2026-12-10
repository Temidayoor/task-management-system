using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.DTOs.Tasks;

public record CreateTaskRequest(string Title, string? Description, DateTimeOffset DueDateUtc, TaskPriority Priority);
