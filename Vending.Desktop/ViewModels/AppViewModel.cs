using CommunityToolkit.Mvvm.ComponentModel;

namespace Vending.Desktop.ViewModels;

public partial class AppViewModel : ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase currentViewModel;

    private readonly LoginViewModel _loginViewModel;
    private readonly RegisterViewModel _registerViewModel;
    private readonly ShellViewModel _shellViewModel;

    public AppViewModel()
    {
        _loginViewModel = new LoginViewModel();
        _registerViewModel = new RegisterViewModel();
        _shellViewModel = new ShellViewModel();

        _loginViewModel.ShowRegisterRequested += OpenRegister;
        _loginViewModel.LoginSucceeded += OpenShell;

        _registerViewModel.ShowLoginRequested += OpenLogin;
        _registerViewModel.RegisterSucceeded += OpenShell;

        currentViewModel = _loginViewModel;
    }

    private void OpenLogin()
    {
        CurrentViewModel = _loginViewModel;
    }

    private void OpenRegister()
    {
        CurrentViewModel = _registerViewModel;
    }

    private void OpenShell()
    {
        CurrentViewModel = _shellViewModel;
    }
}