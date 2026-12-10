using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.Services.Auth;
using TaskManagement.Application.Services.Dashboard;
using TaskManagement.Application.Services.Tasks;

namespace TaskManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, TimeSpan refreshTokenLifetime)
    {
        services.AddValidatorsFromAssemblyContaining<Validators.RegisterRequestValidator>();

        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<IDashboardService, DashboardService>();

        services.AddScoped<IAuthService>(sp => new AuthService(
            sp.GetRequiredService<IApplicationDbContext>(),
            sp.GetRequiredService<IPasswordHasher>(),
            sp.GetRequiredService<IJwtTokenGenerator>(),
            sp.GetRequiredService<IValidator<DTOs.Auth.RegisterRequest>>(),
            sp.GetRequiredService<IValidator<DTOs.Auth.LoginRequest>>(),
            refreshTokenLifetime,
            sp.GetRequiredService<ILogger<AuthService>>()));

        return services;
    }
}
