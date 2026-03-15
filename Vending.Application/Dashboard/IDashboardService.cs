namespace Vending.Application.Dashboard;

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardAsync();
}