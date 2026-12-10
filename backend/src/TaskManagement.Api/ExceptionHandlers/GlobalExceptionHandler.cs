using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Api.ExceptionHandlers;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, title, errors) = exception switch
        {
            ValidationException validationException => (
                StatusCodes.Status400BadRequest,
                "One or more validation errors occurred.",
                validationException.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())),
            DomainValidationException domainException => (
                StatusCodes.Status400BadRequest,
                domainException.Message,
                null),
            UnauthorizedAccessException unauthorizedException => (
                StatusCodes.Status401Unauthorized,
                unauthorizedException.Message,
                null),
            NotFoundException notFoundException => (
                StatusCodes.Status404NotFound,
                notFoundException.Message,
                null),
            DbUpdateConcurrencyException => (
                StatusCodes.Status409Conflict,
                "The task was modified by another request. Reload and try again.",
                null),
            InvalidOperationException invalidOperationException => (
                StatusCodes.Status409Conflict,
                invalidOperationException.Message,
                null),
            _ => (0, string.Empty, null)
        };

        if (statusCode == 0)
        {
            _logger.LogError(exception, "Unhandled exception for traceId {TraceId}.", httpContext.TraceIdentifier);
            return false;
        }

        _logger.LogWarning(exception, "Handled exception ({StatusCode}) for traceId {TraceId}.", statusCode, httpContext.TraceIdentifier);

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Extensions = { ["traceId"] = httpContext.TraceIdentifier }
        };

        if (errors is { Count: > 0 })
        {
            problemDetails.Extensions["errors"] = errors;
        }

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}
