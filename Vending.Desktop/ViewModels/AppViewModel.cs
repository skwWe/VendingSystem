using Vending.Application.Auth;

namespace Vending.Desktop.ViewModels;

public class AppViewModel : ViewModelBase
{
    private readonly AppSession _session;
    private readonly IAuthService _authService;

    private ViewModelBase _currentViewModel = null!;

    public ViewModelBase CurrentViewModel
    {
        get => _currentViewModel;
        set
        {
            _currentViewModel = value;
            OnPropertyChanged();
        }
    }

    public AppViewModel()
    {
        _session = new AppSession();
        _authService = new AuthService();

        ShowLogin();
    }

    private void ShowLogin()
    {
        var loginVm = new LoginViewModel(_authService, _session);
        loginVm.LoginSucceeded += OnLoginSucceeded;
        CurrentViewModel = loginVm;
    }

    private void OnLoginSucceeded()
    {
        CurrentViewModel = new ShellViewModel();
    }
}