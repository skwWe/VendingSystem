using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace Vending.Desktop.ViewModels;

public partial class ShellViewModel: ViewModelBase
{
    private readonly HomeViewModel _homeViewModel;
    private readonly MachinesViewModel _machinesViewModel;
    private readonly CompaniesViewModel _companiesViewModel;

    [ObservableProperty]
    private ViewModelBase currentViewModel;

    public ShellViewModel()
    {
        _homeViewModel = new HomeViewModel();
        _machinesViewModel = new MachinesViewModel();
        _companiesViewModel = new CompaniesViewModel();
        currentViewModel = _homeViewModel;
    }

    [RelayCommand]
    private void ShowHome()
    {
        CurrentViewModel = _homeViewModel;
    }

    [RelayCommand]
    private void ShowMachines()
    {
        CurrentViewModel = _machinesViewModel;
    }
    [RelayCommand]
    private void ShowCompanies()
    {
        CurrentViewModel = _companiesViewModel;
    }
}
