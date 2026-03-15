using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vending.Application.Auth;

namespace Vending.Desktop.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly IAuthService _authService;
    private readonly AppSession _session;

    public event Action? LoginSucceeded;

    public LoginViewModel(IAuthService authService, AppSession session)
    {
        _authService = authService;
        _session = session;
    }

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [RelayCommand]
    private async Task Login()
    {
        var user = await _authService.LoginAsync(Email, Password);

        if (user == null)
        {
            ErrorMessage = "Неверный логин или пароль";
            return;
        }

        ErrorMessage = string.Empty;
        _session.CurrentUser = user;
        LoginSucceeded?.Invoke();
    }
}