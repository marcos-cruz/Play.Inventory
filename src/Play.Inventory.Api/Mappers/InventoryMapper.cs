using Play.Catalog.Contracts;
using Play.Inventory.Api.Entities;

namespace Play.Inventory.Api.Mappers
{
    public static class InventoryMapper
    {
        public static CatalogItem AsEntity(this CatalogItemCreated catalogItemCreated)
        {
            return new CatalogItem()
            {
                Id = catalogItemCreated.ItemId,
                CreatedDate = DateTimeOffset.UtcNow,
                Name = catalogItemCreated.Name,
                Description = catalogItemCreated.Description,
            };
        }

        public static CatalogItem AsEntity(this CatalogItemUpdated catalogItemUpdated)
        {
            return new CatalogItem()
            {
                Id = catalogItemUpdated.ItemId,
                CreatedDate = DateTimeOffset.UtcNow,
                Name = catalogItemUpdated.Name,
                Description = catalogItemUpdated.Description,
            };
        }
    }
}