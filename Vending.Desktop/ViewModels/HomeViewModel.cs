using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.ObjectModel;
using Vending.Application.Dashboard;
using Vending.Domain.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Vending.Desktop.ViewModels;

public partial class HomeViewModel : ViewModelBase
{
    [ObservableProperty]
    private int totalMachines;

    [ObservableProperty]
    private int activeMachines;

    [ObservableProperty]
    private decimal totalRevenue;

    [ObservableProperty]
    private int companiesCount;

    [ObservableProperty]
    private int productsCount;

    [ObservableProperty]
    private double networkEfficiencyPercent;

    [ObservableProperty]
    private double networkStatePercent;

    public ObservableCollection<NewsItemViewModel> News { get; } = new();

    public ObservableCollection<ChartBarViewModel> SalesBars { get; } = new();

    public HomeViewModel(IDashboardService dashboardService)
    {
        LoadAsync(dashboardService);
    }

    private async void LoadAsync(IDashboardService dashboardService)
    {
        var data = await dashboardService.GetDashboardAsync();

        TotalMachines = data.TotalMachines;
        ActiveMachines = data.ActiveMachines;
        TotalRevenue = data.TotalRevenue;
        CompaniesCount = data.CompaniesCount;
        ProductsCount = data.ProductsCount;

        NetworkEfficiencyPercent = 74;
        NetworkStatePercent = 62;

        News.Clear();
        News.Add(new NewsItemViewModel("2025-03-21", "Завершено обновление ПО на части автоматов"));
        News.Add(new NewsItemViewModel("2025-03-19", "Добавлены новые точки размещения"));
        News.Add(new NewsItemViewModel("2025-03-17", "Плановое обслуживание сети завершено"));
        News.Add(new NewsItemViewModel("2025-03-12", "Обновлены товарные категории"));
        News.Add(new NewsItemViewModel("2025-03-10", "Подготовлен отчёт по продажам"));

        SalesBars.Clear();
        SalesBars.Add(new ChartBarViewModel("01.03", 120));
        SalesBars.Add(new ChartBarViewModel("02.03", 180));
        SalesBars.Add(new ChartBarViewModel("03.03", 160));
        SalesBars.Add(new ChartBarViewModel("04.03", 220));
        SalesBars.Add(new ChartBarViewModel("05.03", 350));
        SalesBars.Add(new ChartBarViewModel("06.03", 470));
        SalesBars.Add(new ChartBarViewModel("07.03", 520));
        SalesBars.Add(new ChartBarViewModel("08.03", 490));
        SalesBars.Add(new ChartBarViewModel("09.03", 530));
        SalesBars.Add(new ChartBarViewModel("10.03", 510));
    }
}

public partial class NewsItemViewModel : ObservableObject
{
    [ObservableProperty]
    private string date;

    [ObservableProperty]
    private string title;

    public NewsItemViewModel(string date, string title)
    {
        Date = date;
        Title = title;
    }
}

public partial class ChartBarViewModel : ObservableObject
{
    [ObservableProperty]
    private string label;

    [ObservableProperty]
    private double value;

    public double Height => Math.Max(20, Value * 0.35);

    public ChartBarViewModel(string label, double value)
    {
        Label = label;
        Value = value;
    }
}