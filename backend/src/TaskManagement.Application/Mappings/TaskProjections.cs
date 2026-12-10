using System.Linq.Expressions;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Mappings;

public static class TaskProjections
{
    public static readonly Expression<Func<TaskItem, TaskResponse>> ToResponse = t => new TaskResponse(
        t.Id,
        t.Title,
        t.Description,
        t.DueDateUtc,
        t.Priority,
        t.Status,
        t.Status != TaskItemStatus.Completed && t.DueDateUtc < DateTimeOffset.UtcNow,
        t.RowVersion,
        t.CreatedAtUtc,
        t.UpdatedAtUtc);
}
