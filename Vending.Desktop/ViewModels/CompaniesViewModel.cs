using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vending.Application.Companies;
using Vending.Infrastructure.Services;

namespace Vending.Desktop.ViewModels;

public partial class CompaniesViewModel : ViewModelBase
{
    private readonly ICompanyService _companyService;
    private List<CompanyDto> _allCompanies = new();

    public ObservableCollection<CompanyDto> Companies { get; } = new();

    [ObservableProperty]
    private string newCompanyName = string.Empty;

    [ObservableProperty]
    private string selectedCompanyName = string.Empty;

    [ObservableProperty]
    private CompanyDto? selectedCompany;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    public CompaniesViewModel()
        : this(new CompanyService())
    {
    }

    public CompaniesViewModel(ICompanyService companyService)
    {
        _companyService = companyService;
        _ = LoadAsync();
    }

    partial void OnSelectedCompanyChanged(CompanyDto? value)
    {
        SelectedCompanyName = value?.CompanyName ?? string.Empty;
    }

    partial void OnSearchTextChanged(string value)
    {
        ApplyFilter();
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            IsBusy = true;
            StatusMessage = string.Empty;

            _allCompanies = await _companyService.GetAllAsync();
            ApplyFilter();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Ошибка загрузки: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddCompanyAsync()
    {
        if (IsBusy)
            return;

        try
        {
            if (string.IsNullOrWhiteSpace(NewCompanyName))
            {
                StatusMessage = "Введите название компании.";
                return;
            }

            IsBusy = true;
            await _companyService.CreateAsync(NewCompanyName);
            NewCompanyName = string.Empty;

            await LoadAsync();
            StatusMessage = "Компания добавлена.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Ошибка добавления: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task UpdateCompanyAsync()
    {
        if (IsBusy)
            return;

        try
        {
            if (SelectedCompany is null)
            {
                StatusMessage = "Выберите компанию.";
                return;
            }

            if (string.IsNullOrWhiteSpace(SelectedCompanyName))
            {
                StatusMessage = "Введите новое название.";
                return;
            }

            IsBusy = true;

            var success = await _companyService.UpdateAsync(
                SelectedCompany.CompanyId,
                SelectedCompanyName);

            if (!success)
            {
                StatusMessage = "Компания не найдена.";
                return;
            }

            await LoadAsync();
            StatusMessage = "Компания обновлена.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Ошибка обновления: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task DeleteCompanyAsync()
    {
        if (IsBusy)
            return;

        try
        {
            if (SelectedCompany is null)
            {
                StatusMessage = "Выберите компанию.";
                return;
            }

            IsBusy = true;

            var success = await _companyService.DeleteAsync(SelectedCompany.CompanyId);

            if (!success)
            {
                StatusMessage = "Компания не найдена.";
                return;
            }

            SelectedCompany = null;
            SelectedCompanyName = string.Empty;

            await LoadAsync();
            StatusMessage = "Компания удалена.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Ошибка удаления: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ApplyFilter()
    {
        var filtered = string.IsNullOrWhiteSpace(SearchText)
            ? _allCompanies
            : _allCompanies
                .Where(x => x.CompanyName.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
                .ToList();

        Companies.Clear();
        foreach (var company in filtered)
            Companies.Add(company);

        StatusMessage = $"Всего компаний: {Companies.Count}";
    }
}