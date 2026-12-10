using TaskManagement.Application.DTOs.Tasks;

namespace TaskManagement.Application.Interfaces;

public interface IDashboardService
{
    Task<TaskSummaryResponse> GetSummaryAsync(Guid userId, CancellationToken cancellationToken);
}
