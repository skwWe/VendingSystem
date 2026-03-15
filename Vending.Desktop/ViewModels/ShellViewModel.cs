using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vending.Application.Dashboard;

namespace Vending.Desktop.ViewModels;

public partial class ShellViewModel : ViewModelBase
{
    private readonly IDashboardService _dashboardService;

    private readonly HomeViewModel _homeViewModel;
    private readonly MachinesViewModel _machinesViewModel;
    private readonly CompaniesViewModel _companiesViewModel;

    [ObservableProperty]
    private ViewModelBase currentViewModel;

    [ObservableProperty]
    private string pageTitle = "Главная";

    public ShellViewModel()
    {
        _dashboardService = new DashboardService();

        _homeViewModel = new HomeViewModel(_dashboardService);
        _machinesViewModel = new MachinesViewModel();
        _companiesViewModel = new CompaniesViewModel();

        currentViewModel = _homeViewModel;
    }

    [RelayCommand]
    private void ShowHome()
    {
        PageTitle = "Главная";
        CurrentViewModel = _homeViewModel;
    }

    [RelayCommand]
    private void ShowMachines()
    {
        PageTitle = "Торговые автоматы";
        CurrentViewModel = _machinesViewModel;
    }

    [RelayCommand]
    private void ShowCompanies()
    {
        PageTitle = "Компании";
        CurrentViewModel = _companiesViewModel;
    }
}