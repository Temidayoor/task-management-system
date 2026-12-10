namespace TaskManagement.Application.Interfaces;

public interface ICurrentUserService
{
    Guid UserId { get; }
}
