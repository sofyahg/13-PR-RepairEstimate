using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RepairEstimate.Services;
using RepairEstimate.ViewModels;
using RepairEstimate.Views;

namespace RepairEstimate;

public partial class App : Application
{
    private ServiceProvider? services;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        services = new ServiceCollection()
            .AddSingleton<NavigationViewModel>()
            .AddSingleton<IMaterialRepository, MaterialRepository>()
            .AddSingleton<IDialogService, WpfDialogService>()
            .AddDbContextFactory<EstimateDbContext>()
            .AddSingleton<AddMaterialViewModel>()
            .AddSingleton<EditMaterialViewModel>()
            .AddSingleton<DashboardViewModel>()
            .AddSingleton<MainWindow>()
            .BuildServiceProvider();

        var dashboard = services.GetRequiredService<DashboardViewModel>();
        services.GetRequiredService<NavigationViewModel>().SetHome(dashboard);
        MainWindow = services.GetRequiredService<MainWindow>();
        MainWindow.Show();
        await dashboard.LoadCommand.ExecuteAsync(null);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        services?.Dispose();
        base.OnExit(e);
    }
}
