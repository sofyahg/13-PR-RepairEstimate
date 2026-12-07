using Microsoft.EntityFrameworkCore;
using RepairEstimate.Models;

namespace RepairEstimate.Services;

public sealed class EstimateDbContext : DbContext
{
    public EstimateDbContext() { }

    public EstimateDbContext(DbContextOptions<EstimateDbContext> options) : base(options) { }

    public DbSet<MaterialItem> Materials => Set<MaterialItem>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var server = Environment.GetEnvironmentVariable("REPAIR_ESTIMATE_SQL_SERVER") ?? @"(localdb)\MSSQLLocalDB";
        options.UseSqlServer(
            $"Server={server};Database=RepairEstimate19;" +
            "Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<MaterialItem>().Property(item => item.Unit).HasMaxLength(32);
        builder.Entity<MaterialItem>().Property(item => item.Quantity).HasPrecision(28, 18);
        builder.Entity<MaterialItem>().Property(item => item.UnitPrice).HasPrecision(28, 18);

        builder.Entity<MaterialItem>().HasData(
            new MaterialItem { Id = 1, Name = "Ламинат", Unit = "м²", Quantity = 18, UnitPrice = 950, IncludeReserve = true },
            new MaterialItem { Id = 2, Name = "Краска для стен", Unit = "л", Quantity = 7.5m, UnitPrice = 520 },
            new MaterialItem { Id = 3, Name = "Плинтус", Unit = "м", Quantity = 16, UnitPrice = 180, IncludeReserve = true },
            new MaterialItem { Id = 4, Name = "Розетка", Unit = "шт.", Quantity = 5, UnitPrice = 340 });
    }
}
