using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Services.Dashboard;

public class DashboardService : IDashboardService
{
    private readonly IApplicationDbContext _dbContext;

    public DashboardService(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<TaskSummaryResponse> GetSummaryAsync(Guid userId, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;

        var summary = await _dbContext.Tasks
            .AsNoTracking()
            .Where(t => t.UserId == userId)
            .GroupBy(t => 1)
            .Select(g => new TaskSummaryResponse(
                g.Count(),
                g.Count(t => t.Status == TaskItemStatus.Pending),
                g.Count(t => t.Status == TaskItemStatus.InProgress),
                g.Count(t => t.Status == TaskItemStatus.Completed),
                g.Count(t => t.Status != TaskItemStatus.Completed && t.DueDateUtc < now)))
            .FirstOrDefaultAsync(cancellationToken);

        return summary ?? new TaskSummaryResponse(0, 0, 0, 0, 0);
    }
}
