using MassTransit;

using Play.Catalog.Contracts;
using Play.Common.Repositories;
using Play.Inventory.Api.Entities;
using Play.Inventory.Api.Mappers;

namespace Play.Inventory.Api.Consumers
{
    public class CatalogItemCreatedConsumer : IConsumer<CatalogItemCreated>
    {
        private readonly IRepository<CatalogItem> _repository;

        public CatalogItemCreatedConsumer(IRepository<CatalogItem> repository)
        {
            _repository = repository;
        }

        public async Task Consume(ConsumeContext<CatalogItemCreated> context)
        {
            var message = context.Message;

            var item = await _repository.GetByIdAsync(message.ItemId);

            if (item is null)
            {
                item = message.AsEntity();

                await _repository.CreateAsync(item);
            }
        }
    }
}