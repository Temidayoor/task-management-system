using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Tasks;

namespace TaskManagement.Application.Interfaces;

public interface ITaskService
{
    Task<TaskResponse> CreateAsync(Guid userId, CreateTaskRequest request, CancellationToken cancellationToken);
    Task<TaskResponse> GetByIdAsync(Guid userId, Guid taskId, CancellationToken cancellationToken);
    Task<PagedResult<TaskResponse>> GetListAsync(Guid userId, TaskListQuery query, CancellationToken cancellationToken);
    Task<TaskResponse> UpdateAsync(Guid userId, Guid taskId, UpdateTaskRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid userId, Guid taskId, CancellationToken cancellationToken);
}
