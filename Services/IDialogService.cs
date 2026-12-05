namespace RepairEstimate.Services;

public interface IDialogService
{
    bool ConfirmDeletion(string name);
    void ShowError(string message);
}
