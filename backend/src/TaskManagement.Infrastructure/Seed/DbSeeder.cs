using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Infrastructure.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(IApplicationDbContext dbContext, IPasswordHasher passwordHasher)
    {
        var seedExists = await dbContext.Users.AnyAsync(u => u.Email == "demo@taskmanagement.local");
        if (seedExists)
        {
            return;
        }

        var user = User.Create("Demo User", "demo@taskmanagement.local", string.Empty);
        user.SetPasswordHash(passwordHasher.Hash(user, "Password123!"));
        dbContext.Users.Add(user);

        dbContext.Tasks.Add(TaskItem.Create(user.Id, "Prepare sprint demo", "Walk through the task board", DateTimeOffset.UtcNow.AddDays(2), TaskPriority.High));
        dbContext.Tasks.Add(TaskItem.Create(user.Id, "Review pull requests", null, DateTimeOffset.UtcNow.AddDays(1), TaskPriority.Medium));
        dbContext.Tasks.Add(TaskItem.Create(user.Id, "Update documentation", null, DateTimeOffset.UtcNow.AddDays(5), TaskPriority.Low));

        await dbContext.SaveChangesAsync();
    }
}
