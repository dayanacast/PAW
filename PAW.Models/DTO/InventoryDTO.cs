namespace PAW.Models.DTO;

public class InventoryDTO
{
    public int InventoryId { get; set; }
    public int? ProductId { get; set; }
    public decimal? UnitPrice { get; set; }
    public int? UnitsInStock { get; set; }
    public DateTime? DateAdded { get; set; }
    public DateTime? LastUpdated { get; set; }
    public string? ModifiedBy { get; set; }

    public static InventoryDTO ConvertFrom(Inventory inventory)
    {
        return new InventoryDTO
        {
            InventoryId = inventory.InventoryId,
            ProductId = inventory.ProductId,
            UnitPrice = inventory.UnitPrice,
            UnitsInStock = inventory.UnitsInStock,
            DateAdded = inventory.DateAdded,
            LastUpdated = inventory.LastUpdated,
            ModifiedBy = inventory.ModifiedBy
        };
    }

    public static Inventory ConvertTo(InventoryDTO inventoryDTO)
    {
        return new Inventory
        {
            InventoryId = inventoryDTO.InventoryId,
            ProductId = inventoryDTO.ProductId,
            UnitPrice = inventoryDTO.UnitPrice,
            UnitsInStock = inventoryDTO.UnitsInStock,
            DateAdded = inventoryDTO.DateAdded,
            LastUpdated = inventoryDTO.LastUpdated,
            ModifiedBy = inventoryDTO.ModifiedBy
        };
    }
}
