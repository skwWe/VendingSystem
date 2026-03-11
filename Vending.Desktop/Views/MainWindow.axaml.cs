using Avalonia.Controls;
using Vending.Desktop.ViewModels;

namespace Vending.Desktop.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new AppViewModel();
    }
}