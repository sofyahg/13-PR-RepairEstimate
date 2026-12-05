using System.Windows;
using RepairEstimate.ViewModels;

namespace RepairEstimate.Views;

public partial class MainWindow : Window
{
    public MainWindow(NavigationViewModel navigation)
    {
        InitializeComponent();
        DataContext = navigation;
    }
}
