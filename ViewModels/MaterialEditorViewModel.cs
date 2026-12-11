using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RepairEstimate.Models;
using RepairEstimate.Services;

namespace RepairEstimate.ViewModels;

public abstract partial class MaterialEditorViewModel : ObservableObject
{
    private readonly IMaterialRepository repository;
    private readonly IDialogService dialogs;
    private int materialId;

    protected MaterialEditorViewModel(IMaterialRepository repository,
        NavigationViewModel navigation, IDialogService dialogs)
    {
        this.repository = repository;
        this.dialogs = dialogs;
        Navigation = navigation;
        repository.PropertyChanged += (_, _) => SaveCommand.NotifyCanExecuteChanged();
    }

    public NavigationViewModel Navigation { get; }
    public abstract string Title { get; }
    public string[] Units { get; } = { "м²", "м", "л", "кг", "шт." };

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string materialName = "";

    [ObservableProperty]
    private string unit = "м²";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string quantityText = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string priceText = "";

    [ObservableProperty]
    private bool includeReserve;

    public void Prepare(MaterialItem? material)
    {
        materialId = material?.Id ?? 0;
        MaterialName = material?.Name ?? "";
        Unit = material?.Unit ?? "м²";
        QuantityText = material?.Quantity.ToString("0.##################", CultureInfo.CurrentCulture) ?? "";
        PriceText = material?.UnitPrice.ToString("0.##################", CultureInfo.CurrentCulture) ?? "";
        IncludeReserve = material?.IncludeReserve ?? false;
    }

    private static bool TryNumber(string input, out decimal value) =>
        decimal.TryParse(input.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out value)
        && value <= 1_000_000_000m && decimal.Round(value, 18) == value;

    private bool CanSave() => !repository.IsBusy && repository.IsLoaded
        && MaterialName.Trim().Length is > 0 and <= 100
        && TryNumber(QuantityText, out var quantity) && quantity > 0
        && TryNumber(PriceText, out _);

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        if (!CanSave())
            return;

        TryNumber(QuantityText, out var quantity);
        TryNumber(PriceText, out var price);
        var material = new MaterialItem
        {
            Id = materialId, Name = MaterialName.Trim(), Unit = Unit,
            Quantity = quantity, UnitPrice = price, IncludeReserve = IncludeReserve
        };

        repository.IsBusy = true;
        try
        {
            await repository.SaveAsync(material);
        }
        catch (Exception ex)
        {
            dialogs.ShowError(ex.GetBaseException().Message);
            return;
        }
        finally
        {
            repository.IsBusy = false;
        }

        Navigation.Back();
    }
}

public sealed class AddMaterialViewModel(IMaterialRepository repository,
    NavigationViewModel navigation, IDialogService dialogs)
    : MaterialEditorViewModel(repository, navigation, dialogs)
{
    public override string Title => "Добавление материала";
}

public sealed class EditMaterialViewModel(IMaterialRepository repository,
    NavigationViewModel navigation, IDialogService dialogs)
    : MaterialEditorViewModel(repository, navigation, dialogs)
{
    public override string Title => "Редактирование материала";
}
