using System.Collections.ObjectModel;
using System.Collections.Specialized;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RepairEstimate.Models;
using RepairEstimate.Services;

namespace RepairEstimate.ViewModels;

public sealed partial class DashboardViewModel : ObservableObject
{
    private readonly IMaterialRepository repository;
    private readonly NavigationViewModel navigation;
    private readonly AddMaterialViewModel addPage;
    private readonly EditMaterialViewModel editPage;
    private readonly IDialogService dialogs;

    public DashboardViewModel(IMaterialRepository repository, NavigationViewModel navigation,
        AddMaterialViewModel addPage, EditMaterialViewModel editPage, IDialogService dialogs)
    {
        this.repository = repository;
        this.navigation = navigation;
        this.addPage = addPage;
        this.editPage = editPage;
        this.dialogs = dialogs;
        ((INotifyCollectionChanged)Materials).CollectionChanged +=
            (_, _) => OnPropertyChanged(nameof(TotalCost));
        repository.PropertyChanged += (_, _) => RefreshCommands();
    }

    public ReadOnlyObservableCollection<MaterialItem> Materials => repository.Materials;
    public decimal TotalCost => Materials.Sum(item => item.Cost);

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteCommand))]
    private MaterialItem? selectedMaterial;

    [ObservableProperty]
    private string status = "";

    private void RefreshCommands()
    {
        LoadCommand.NotifyCanExecuteChanged();
        AddCommand.NotifyCanExecuteChanged();
        EditCommand.NotifyCanExecuteChanged();
        DeleteCommand.NotifyCanExecuteChanged();
    }

    private bool CanLoad() => !repository.IsBusy && !repository.IsLoaded;
    private bool CanAdd() => !repository.IsBusy && repository.IsLoaded;
    private bool HasSelection() => CanAdd() && SelectedMaterial is not null;

    [RelayCommand(CanExecute = nameof(CanLoad))]
    private async Task LoadAsync()
    {
        repository.IsBusy = true;
        Status = "Загрузка сметы…";
        try
        {
            await repository.LoadAsync();
            Status = "Смета загружена.";
        }
        catch (Exception ex)
        {
            Status = "Не удалось загрузить смету. Повтори загрузку после проверки подключения.";
            dialogs.ShowError(ex.GetBaseException().Message);
        }
        finally
        {
            repository.IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanAdd))]
    private void Add()
    {
        addPage.Prepare(null);
        navigation.Open(addPage);
    }

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void Edit()
    {
        if (SelectedMaterial is not { } material)
            return;
        editPage.Prepare(material);
        navigation.Open(editPage);
    }

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private async Task DeleteAsync()
    {
        if (SelectedMaterial is not { } material || !dialogs.ConfirmDeletion(material.Name))
            return;

        repository.IsBusy = true;
        try
        {
            await repository.DeleteAsync(material);
            SelectedMaterial = null;
            Status = "Материал удалён.";
        }
        catch (Exception ex)
        {
            dialogs.ShowError(ex.GetBaseException().Message);
        }
        finally
        {
            repository.IsBusy = false;
        }
    }
}
