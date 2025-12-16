using Play.Inventory.Api.Entities;

namespace Play.Inventory.Api.Mappers
{
    public static class InventoryMapper
    {
        public static InventoryItemDto AsDto(this InventoryItem inventoryItem, string name, string? description)
        {
            return new InventoryItemDto(inventoryItem.CatalogItemId, name, description, inventoryItem.Quantity, inventoryItem.AcquiredDate);
        }

        public static InventoryItem AsEntity(this GrantItemDto grantItemDto)
        {
            return new InventoryItem()
            {
                Id = Guid.NewGuid(),
                CreatedDate = DateTimeOffset.UtcNow,
                UserId = grantItemDto.UserId,
                CatalogItemId = grantItemDto.CatalogItemId,
                Quantity = grantItemDto.Quantity,
                AcquiredDate = DateTimeOffset.UtcNow
            };
        }
    }
}