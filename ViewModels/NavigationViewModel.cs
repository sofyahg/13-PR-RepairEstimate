using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RepairEstimate.Services;

namespace RepairEstimate.ViewModels;

public sealed partial class NavigationViewModel : ObservableObject
{
    private readonly IMaterialRepository repository;
    private readonly Stack<ObservableObject> history = new();

    public NavigationViewModel(IMaterialRepository repository)
    {
        this.repository = repository;
        repository.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(IMaterialRepository.IsBusy))
                BackCommand.NotifyCanExecuteChanged();
        };
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(BackCommand))]
    private ObservableObject? currentViewModel;

    public void SetHome(ObservableObject page)
    {
        history.Clear();
        CurrentViewModel = page;
    }

    public void Open(ObservableObject page)
    {
        if (repository.IsBusy || CurrentViewModel is null)
            return;
        history.Push(CurrentViewModel);
        CurrentViewModel = page;
    }

    private bool CanGoBack() => history.Count > 0 && !repository.IsBusy;

    [RelayCommand(CanExecute = nameof(CanGoBack))]
    public void Back()
    {
        if (CanGoBack())
            CurrentViewModel = history.Pop();
    }
}
