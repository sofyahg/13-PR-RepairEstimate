using System.Collections.ObjectModel;
using Moq;
using RepairEstimate.Models;
using RepairEstimate.Services;
using RepairEstimate.ViewModels;
using Xunit;

namespace RepairEstimate.Tests;

public sealed class ViewModelTests
{
    private readonly Mock<IMaterialRepository> repository = new();
    private readonly Mock<IDialogService> dialogs = new();
    private readonly ObservableCollection<MaterialItem> materials = new();

    private (DashboardViewModel Dashboard, NavigationViewModel Navigation,
        AddMaterialViewModel Add, EditMaterialViewModel Edit) Create(bool loaded = true)
    {
        repository.SetupProperty(value => value.IsBusy);
        repository.SetupGet(value => value.IsLoaded).Returns(loaded);
        repository.SetupGet(value => value.Materials)
            .Returns(new ReadOnlyObservableCollection<MaterialItem>(materials));
        var navigation = new NavigationViewModel(repository.Object);
        var add = new AddMaterialViewModel(repository.Object, navigation, dialogs.Object);
        var edit = new EditMaterialViewModel(repository.Object, navigation, dialogs.Object);
        var dashboard = new DashboardViewModel(repository.Object, navigation, add, edit, dialogs.Object);
        navigation.SetHome(dashboard);
        return (dashboard, navigation, add, edit);
    }

    [Theory]
    [InlineData("", "1", "10", false)]
    [InlineData("Краска", "0", "10", false)]
    [InlineData("Краска", "1", "-1", false)]
    [InlineData("Краска", "1", "?", false)]
    [InlineData("Краска", "1000000000", "0", true)]
    [InlineData("Краска", "1000000001", "0", false)]
    [InlineData("Краска", "1,5", "0", true)]
    public void SaveCommandValidatesInput(string name, string quantity, string price, bool allowed)
    {
        var (_, _, add, _) = Create();
        add.MaterialName = name;
        add.QuantityText = quantity;
        add.PriceText = price;
        Assert.Equal(allowed, add.SaveCommand.CanExecute(null));
    }

    [Fact]
    public async Task LoadFailureShowsErrorAndAllowsRetry()
    {
        var (dashboard, _, _, _) = Create(loaded: false);
        repository.Setup(value => value.LoadAsync()).ThrowsAsync(new InvalidOperationException("SQL offline"));

        await dashboard.LoadCommand.ExecuteAsync(null);

        Assert.Contains("Не удалось", dashboard.Status);
        Assert.True(dashboard.LoadCommand.CanExecute(null));
        Assert.False(repository.Object.IsBusy);
        dialogs.Verify(value => value.ShowError("SQL offline"), Times.Once);
    }

    [Fact]
    public async Task ARunningLoadDisablesCommands()
    {
        var (dashboard, _, _, _) = Create(loaded: false);
        var pending = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        repository.Setup(value => value.LoadAsync()).Returns(pending.Task);

        var operation = dashboard.LoadCommand.ExecuteAsync(null);
        Assert.False(dashboard.LoadCommand.CanExecute(null));
        Assert.False(dashboard.AddCommand.CanExecute(null));

        pending.SetResult();
        await operation;
        Assert.False(repository.Object.IsBusy);
        repository.Verify(value => value.LoadAsync(), Times.Once);
    }

    [Fact]
    public async Task SaveUsesParsedValuesAndReturnsToDashboard()
    {
        var (dashboard, navigation, add, _) = Create();
        dashboard.AddCommand.Execute(null);
        add.MaterialName = "  Валик  ";
        add.QuantityText = "1,5";
        add.PriceText = "100";
        add.IncludeReserve = true;
        repository.Setup(value => value.SaveAsync(It.IsAny<MaterialItem>())).Returns(Task.CompletedTask);

        await add.SaveCommand.ExecuteAsync(null);

        repository.Verify(value => value.SaveAsync(It.Is<MaterialItem>(item =>
            item.Id == 0 && item.Name == "Валик" && item.Quantity == 1.5m && item.Cost == 165m)), Times.Once);
        Assert.Same(dashboard, navigation.CurrentViewModel);
    }

    [Fact]
    public async Task EditKeepsExistingIdentifier()
    {
        var (dashboard, navigation, _, edit) = Create();
        dashboard.SelectedMaterial = new MaterialItem { Id = 7, Name = "Ламинат", Quantity = 2, UnitPrice = 80 };
        dashboard.EditCommand.Execute(null);
        Assert.Same(edit, navigation.CurrentViewModel);
        edit.PriceText = "90";
        repository.Setup(value => value.SaveAsync(It.IsAny<MaterialItem>())).Returns(Task.CompletedTask);

        await edit.SaveCommand.ExecuteAsync(null);

        repository.Verify(value => value.SaveAsync(It.Is<MaterialItem>(item =>
            item.Id == 7 && item.UnitPrice == 90m)), Times.Once);
        Assert.Same(dashboard, navigation.CurrentViewModel);
    }

    [Fact]
    public void CollectionChangeNotifiesTotal()
    {
        var (dashboard, _, _, _) = Create();
        var changed = new List<string?>();
        dashboard.PropertyChanged += (_, args) => changed.Add(args.PropertyName);

        materials.Add(new MaterialItem { Quantity = 2, UnitPrice = 10, IncludeReserve = true });

        Assert.Contains(nameof(dashboard.TotalCost), changed);
        Assert.Equal(22m, dashboard.TotalCost);
    }
}
