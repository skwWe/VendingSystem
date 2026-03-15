namespace Vending.Application.Dashboard;

public class DashboardDto
{
    public int TotalMachines { get; set; }
    public int ActiveMachines { get; set; }
    public decimal TotalRevenue { get; set; }
    public int CompaniesCount { get; set; }
    public int ProductsCount { get; set; }
}