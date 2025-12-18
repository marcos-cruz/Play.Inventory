using Play.Common.Entities;

namespace Play.Inventory.Api.Entities
{
    public class CatalogItem : IEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public DateTimeOffset CreatedDate { get; set; } = DateTimeOffset.UtcNow;

        public bool Deleted { get; set; } = false;

        public string Name { get; set; } = default!;

        public string? Description { get; set; }
    }
}