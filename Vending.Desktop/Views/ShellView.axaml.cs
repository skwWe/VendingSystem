using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Vending.Desktop.ViewModels;

namespace Vending.Desktop.Views;

public partial class ShellView : UserControl
{
    public ShellView()
    {
        InitializeComponent();
        DataContext = new ShellViewModel();
    }
}