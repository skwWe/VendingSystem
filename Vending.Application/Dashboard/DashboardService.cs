namespace Vending.Application.Dashboard;

public class DashboardService : IDashboardService
{
    public Task<DashboardDto> GetDashboardAsync()
    {
        return Task.FromResult(new DashboardDto
        {
            TotalMachines = 25,
            ActiveMachines = 21,
            TotalRevenue = 154320.50m,
            CompaniesCount = 6,
            ProductsCount = 48
        });
    }
}