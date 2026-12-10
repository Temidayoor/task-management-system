using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.Mappings;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Application.Services.Tasks;

public class TaskService : ITaskService
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IValidator<CreateTaskRequest> _createValidator;
    private readonly IValidator<UpdateTaskRequest> _updateValidator;
    private readonly ILogger<TaskService> _logger;

    public TaskService(
        IApplicationDbContext dbContext,
        IValidator<CreateTaskRequest> createValidator,
        IValidator<UpdateTaskRequest> updateValidator,
        ILogger<TaskService> logger)
    {
        _dbContext = dbContext;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<TaskResponse> CreateAsync(Guid userId, CreateTaskRequest request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);

        var task = TaskItem.Create(userId, request.Title, request.Description, request.DueDateUtc, request.Priority);

        _dbContext.Tasks.Add(task);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User {UserId} created task {TaskId}.", userId, task.Id);

        return TaskProjections.ToResponse.Compile().Invoke(task);
    }

    public async Task<TaskResponse> GetByIdAsync(Guid userId, Guid taskId, CancellationToken cancellationToken)
    {
        var task = await _dbContext.Tasks
            .AsNoTracking()
            .Where(t => t.Id == taskId && t.UserId == userId)
            .Select(TaskProjections.ToResponse)
            .FirstOrDefaultAsync(cancellationToken);

        if (task is null)
        {
            _logger.LogWarning("User {UserId} requested missing/unowned task {TaskId}.", userId, taskId);
            throw new NotFoundException("Task not found.");
        }

        return task;
    }

    public async Task<PagedResult<TaskResponse>> GetListAsync(Guid userId, TaskListQuery query, CancellationToken cancellationToken)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize is < 1 or > 100 ? 10 : query.PageSize;

        var tasks = _dbContext.Tasks.AsNoTracking().Where(t => t.UserId == userId);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            tasks = tasks.Where(t => t.Title.Contains(query.Search));
        }

        if (query.Status.HasValue)
        {
            tasks = tasks.Where(t => t.Status == query.Status.Value);
        }

        if (query.Priority.HasValue)
        {
            tasks = tasks.Where(t => t.Priority == query.Priority.Value);
        }

        var descending = string.Equals(query.SortOrder, "desc", StringComparison.OrdinalIgnoreCase);

        tasks = query.SortBy?.ToLowerInvariant() switch
        {
            "duedate" => descending ? tasks.OrderByDescending(t => t.DueDateUtc) : tasks.OrderBy(t => t.DueDateUtc),
            "priority" => descending ? tasks.OrderByDescending(t => t.Priority) : tasks.OrderBy(t => t.Priority),
            _ => descending ? tasks.OrderByDescending(t => t.CreatedAtUtc) : tasks.OrderBy(t => t.CreatedAtUtc)
        };

        var totalCount = await tasks.CountAsync(cancellationToken);

        var items = await tasks
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(TaskProjections.ToResponse)
            .ToListAsync(cancellationToken);

        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResult<TaskResponse>(items, page, pageSize, totalCount, totalPages);
    }

    public async Task<TaskResponse> UpdateAsync(Guid userId, Guid taskId, UpdateTaskRequest request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);

        var task = await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId, cancellationToken);
        if (task is null)
        {
            _logger.LogWarning("User {UserId} tried to update missing/unowned task {TaskId}.", userId, taskId);
            throw new NotFoundException("Task not found.");
        }

        _dbContext.Entry(task).Property(nameof(TaskItem.RowVersion)).OriginalValue = request.RowVersion;

        task.UpdateDetails(request.Title, request.Description, request.DueDateUtc, request.Priority, request.Status);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            _logger.LogWarning("Concurrency conflict updating task {TaskId} for user {UserId}.", taskId, userId);
            throw;
        }

        _logger.LogInformation("User {UserId} updated task {TaskId}.", userId, taskId);

        return TaskProjections.ToResponse.Compile().Invoke(task);
    }

    public async Task DeleteAsync(Guid userId, Guid taskId, CancellationToken cancellationToken)
    {
        var task = await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId, cancellationToken);
        if (task is null)
        {
            _logger.LogWarning("User {UserId} tried to delete missing/unowned task {TaskId}.", userId, taskId);
            throw new NotFoundException("Task not found.");
        }

        _dbContext.Tasks.Remove(task);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User {UserId} deleted task {TaskId}.", userId, taskId);
    }
}
