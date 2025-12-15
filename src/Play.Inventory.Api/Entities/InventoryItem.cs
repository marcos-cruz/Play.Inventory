using Play.Common.Entities;

namespace Play.Inventory.Api.Entities
{
    public class InventoryItem : IEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public DateTimeOffset CreatedDate { get; set; } = DateTimeOffset.UtcNow;

        public bool Deleted { get; set; } = false;

        public Guid UserId { get; set; } = Guid.Empty;

        public Guid CatalogItemId { get; set; } = Guid.Empty;

        public int Quantity { get; set; } = 0;

        public DateTimeOffset AcquiredDate { get; set; } = DateTimeOffset.UtcNow;
    }
}