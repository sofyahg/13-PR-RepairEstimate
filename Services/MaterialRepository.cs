using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RepairEstimate.Models;

namespace RepairEstimate.Services;

public sealed partial class MaterialRepository : ObservableObject
{
    private readonly ObservableCollection<MaterialItem> materials = new();

    private readonly IServiceScopeFactory scopeFactory;

    public ReadOnlyObservableCollection<MaterialItem> Materials { get; }

    public MaterialRepository(IServiceScopeFactory scopeFactory)
    {
        this.scopeFactory = scopeFactory;
        Materials = new ReadOnlyObservableCollection<MaterialItem>(materials);
    }

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private bool isLoaded;

    public async Task LoadAsync()
    {
        if (IsLoaded)
            return;

        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<EstimateDbContext>();
        await db.Database.MigrateAsync();
        var rows = await db.Materials.AsNoTracking().OrderBy(item => item.Id).ToListAsync();
        materials.Clear();
        foreach (var row in rows)
            materials.Add(row);
        IsLoaded = true;
    }

    public async Task SaveAsync(MaterialItem material)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<EstimateDbContext>();
        if (material.Id == 0)
        {
            db.Materials.Add(material);
            await db.SaveChangesAsync();
            materials.Add(material);
            return;
        }

        var original = materials.First(item => item.Id == material.Id);
        var index = materials.IndexOf(original);
        db.Materials.Update(material);
        await db.SaveChangesAsync();
        materials[index] = material;
    }

    public async Task DeleteAsync(MaterialItem material)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<EstimateDbContext>();
        db.Materials.Remove(material);
        await db.SaveChangesAsync();
        materials.Remove(material);
    }
}
