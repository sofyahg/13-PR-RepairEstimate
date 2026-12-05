using System.Windows;

namespace RepairEstimate.Services;

public sealed class WpfDialogService : IDialogService
{
    public bool ConfirmDeletion(string name) =>
        MessageBox.Show(Application.Current.MainWindow, $"Удалить материал «{name}»?",
            "Удаление материала", MessageBoxButton.YesNo, MessageBoxImage.Question,
            MessageBoxResult.No) == MessageBoxResult.Yes;

    public void ShowError(string message) =>
        MessageBox.Show(Application.Current.MainWindow, message, "Смета ремонта",
            MessageBoxButton.OK, MessageBoxImage.Error);
}
