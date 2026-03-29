using AiInterview.API.DTOs.Dashboard;

namespace AiInterview.API.Interfaces.Services;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetDashboardAsync(Guid userId);
}
