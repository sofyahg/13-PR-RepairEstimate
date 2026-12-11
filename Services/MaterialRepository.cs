using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.EntityFrameworkCore;
using RepairEstimate.Models;

namespace RepairEstimate.Services;

public sealed partial class MaterialRepository : ObservableObject, IMaterialRepository
{
    private readonly ObservableCollection<MaterialItem> materials = new();

    private readonly IDbContextFactory<EstimateDbContext> contextFactory;

    public ReadOnlyObservableCollection<MaterialItem> Materials { get; }

    public MaterialRepository(IDbContextFactory<EstimateDbContext> contextFactory)
    {
        this.contextFactory = contextFactory;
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

        await using var db = await contextFactory.CreateDbContextAsync();
        await db.Database.MigrateAsync();
        var rows = await db.Materials.AsNoTracking().OrderBy(item => item.Id).ToListAsync();
        materials.Clear();
        foreach (var row in rows)
            materials.Add(row);
        IsLoaded = true;
    }

    public async Task SaveAsync(MaterialItem material)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        if (material.Id == 0)
        {
            db.Materials.Add(material);
            await db.SaveChangesAsync();
            materials.Add(material);
            return;
        }

        var original = materials.First(item => item.Id == material.Id);
        var index = materials.IndexOf(original);
        var stored = await db.Materials.FindAsync(material.Id)
            ?? throw new InvalidOperationException("Материал больше не существует в базе.");
        db.Entry(stored).CurrentValues.SetValues(material);
        await db.SaveChangesAsync();
        materials[index] = material;
    }

    public async Task DeleteAsync(MaterialItem material)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        db.Materials.Remove(material);
        await db.SaveChangesAsync();
        materials.Remove(material);
    }
}
