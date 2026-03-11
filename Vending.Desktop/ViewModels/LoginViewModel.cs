using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace Vending.Desktop.ViewModels
{
    public partial class LoginViewModel : ViewModelBase
    {
        [ObservableProperty]
        private string email = string.Empty;
        [ObservableProperty]
        private string password = string.Empty;
        [ObservableProperty]
        private string errorMessage = string.Empty;

        public event Action? ShowRegisterRequested;
        public event Action? LoginSucceeded;

        [RelayCommand]
        private void Login()
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "Заполните email и password";
                return;
            }

            LoginSucceeded?.Invoke();
        }

        [RelayCommand]
        private void OpenRegister()
        {
            ShowRegisterRequested?.Invoke();
        }
    }
}
