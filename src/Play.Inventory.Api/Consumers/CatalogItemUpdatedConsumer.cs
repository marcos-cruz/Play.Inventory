using MassTransit;

using Play.Catalog.Contracts;
using Play.Common.Repositories;
using Play.Inventory.Api.Entities;
using Play.Inventory.Api.Mappers;

namespace Play.Inventory.Api.Consumers
{
    public class CatalogItemUpdatedConsumer : IConsumer<CatalogItemUpdated>
    {
        private readonly IRepository<CatalogItem> _repository;

        public CatalogItemUpdatedConsumer(IRepository<CatalogItem> repository)
        {
            _repository = repository;
        }

        public async Task Consume(ConsumeContext<CatalogItemUpdated> context)
        {
            var message = context.Message;

            var item = await _repository.GetByIdAsync(message.ItemId);

            if (item is null)
            {
                item = message.AsEntity();

                await _repository.CreateAsync(item);
            }
            else
            {
                item.Name = message.Name;
                item.Description = message.Description;

                await _repository.UpdateAsync(item);
            }
        }
    }
}