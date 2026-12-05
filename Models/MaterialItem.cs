using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RepairEstimate.Models;

public sealed class MaterialItem
{
    public int Id { get; set; }
    [MaxLength(100)]
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "м²";
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IncludeReserve { get; set; }

    [NotMapped]
    public decimal FinalQuantity => IncludeReserve ? Quantity * 1.10m : Quantity;

    [NotMapped]
    public decimal Cost => decimal.Round(FinalQuantity * UnitPrice, 2, MidpointRounding.AwayFromZero);
}
