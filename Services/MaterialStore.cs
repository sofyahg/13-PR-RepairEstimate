using Microsoft.EntityFrameworkCore;
using RepairEstimate.Models;

namespace RepairEstimate.Services;

public sealed class MaterialStore
{
    public async Task<List<MaterialItem>> LoadAsync()
    {
        await using var db = new EstimateDbContext();
        await db.Database.MigrateAsync();
        return await db.Materials.AsNoTracking().OrderBy(item => item.Id).ToListAsync();
    }

    public async Task AddAsync(MaterialItem item)
    {
        await using var db = new EstimateDbContext();
        db.Materials.Add(item);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(MaterialItem item)
    {
        await using var db = new EstimateDbContext();
        db.Materials.Remove(item);
        await db.SaveChangesAsync();
    }
}
