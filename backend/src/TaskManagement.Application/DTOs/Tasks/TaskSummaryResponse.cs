namespace TaskManagement.Application.DTOs.Tasks;

public record TaskSummaryResponse(int Total, int Pending, int InProgress, int Completed, int Overdue);
