using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RepairEstimate.Models;
using RepairEstimate.Services;

namespace RepairEstimate.ViewModels;

public partial class EstimateViewModel : ObservableObject
{
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");
    private readonly MaterialStore store = new();

    public EstimateViewModel()
    {
        Materials.CollectionChanged += (_, _) => OnPropertyChanged(nameof(TotalCost));
        LoadCommand.Execute(null);
    }

    public ObservableCollection<MaterialItem> Materials { get; } = new();
    public IReadOnlyList<string> Units { get; } = new[] { "м²", "м", "л", "кг", "шт." };
    public decimal TotalCost => Materials.Sum(item => item.Cost);

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddCommand))]
    private string materialName = "";

    [ObservableProperty]
    private string unit = "м²";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddCommand))]
    private string quantityText = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddCommand))]
    private string priceText = "";

    [ObservableProperty]
    private bool includeReserve;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(DeleteCommand))]
    private MaterialItem? selectedMaterial;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteCommand))]
    [NotifyCanExecuteChangedFor(nameof(LoadCommand))]
    [NotifyCanExecuteChangedFor(nameof(ResetCommand))]
    private bool isBusy;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteCommand))]
    [NotifyCanExecuteChangedFor(nameof(LoadCommand))]
    private bool isLoaded;

    [ObservableProperty]
    private string status = "";

    private static bool TryReadNumber(string text, out decimal value)
        => decimal.TryParse(text.Trim().Replace('.', ','), NumberStyles.AllowDecimalPoint, Russian, out value)
           && value <= 1_000_000_000m;

    private bool CanLoad() => !IsBusy && !IsLoaded;
    private bool CanAdd() => IsLoaded && !IsBusy
        && MaterialName.Trim().Length is > 0 and <= 100
        && TryReadNumber(QuantityText, out var quantity) && quantity > 0
        && TryReadNumber(PriceText, out _);
    private bool CanDelete() => IsLoaded && !IsBusy && SelectedMaterial is not null;
    private bool CanReset() => !IsBusy;

    [RelayCommand(CanExecute = nameof(CanLoad))]
    private async Task LoadAsync()
    {
        IsBusy = true;
        Status = "Загрузка сметы…";
        try
        {
            var items = await store.LoadAsync();
            Materials.Clear();
            foreach (var item in items)
                Materials.Add(item);
            IsLoaded = true;
            Status = "Смета загружена.";
        }
        catch (Exception ex)
        {
            Status = $"Не удалось загрузить базу. {ex.GetBaseException().Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanAdd))]
    private async Task AddAsync()
    {
        if (!CanAdd())
            return;

        TryReadNumber(QuantityText, out var quantity);
        TryReadNumber(PriceText, out var price);
        var item = new MaterialItem
        {
            Name = MaterialName.Trim(),
            Unit = Unit,
            Quantity = quantity,
            UnitPrice = price,
            IncludeReserve = IncludeReserve
        };

        IsBusy = true;
        try
        {
            await store.AddAsync(item);
            Materials.Add(item);
            Reset();
            Status = "Материал добавлен.";
        }
        catch (Exception ex)
        {
            Status = $"Не удалось сохранить материал. {ex.GetBaseException().Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanDelete))]
    private async Task DeleteAsync()
    {
        if (!CanDelete() || SelectedMaterial is not { } item)
            return;

        IsBusy = true;
        try
        {
            await store.DeleteAsync(item);
            Materials.Remove(item);
            SelectedMaterial = null;
            Status = "Материал удалён.";
        }
        catch (Exception ex)
        {
            Status = $"Не удалось удалить материал. {ex.GetBaseException().Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanReset))]
    private void Reset()
    {
        MaterialName = "";
        Unit = "м²";
        QuantityText = "";
        PriceText = "";
        IncludeReserve = false;
    }
}
