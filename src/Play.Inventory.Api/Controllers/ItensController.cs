using Microsoft.AspNetCore.Mvc;

using Play.Common.Repositories;
using Play.Inventory.Api.Clients;
using Play.Inventory.Api.Entities;
using Play.Inventory.Api.Mappers;

namespace Play.Inventory.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItensController : ControllerBase
    {
        private readonly IRepository<InventoryItem> _repository;
        private readonly CatalogClient _catalogClient;

        public ItensController(IRepository<InventoryItem> repository, CatalogClient catalogClient)
        {
            _repository = repository;
            _catalogClient = catalogClient;
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<IEnumerable<InventoryItemDto>>> GetAsync(Guid userId)
        {
            if (userId == Guid.Empty)
            {
                return BadRequest();
            }

            var inventoryItensEntities = await _repository.GetAllAsync(item => item.UserId == userId);
            if (inventoryItensEntities == null || inventoryItensEntities.Count == 0)
            {
                return NotFound();
            }

            var catalogItens = await _catalogClient.GetCatalogItensAsync();

            if (catalogItens != null && catalogItens.Items != null)
            {
                var inventoryItensDtos = inventoryItensEntities.Select(inventoryItem =>
                {
                    var catalogItem = catalogItens.Items.Single(catalogItem => catalogItem.Id == inventoryItem.CatalogItemId);

                    return inventoryItem.AsDto(catalogItem.Name, catalogItem.Description);
                });

                return Ok(inventoryItensDtos);
            }

            var itens = inventoryItensEntities.Select(item => item.AsDto("", ""));

            return Ok(itens);
        }

        [HttpPost]
        public async Task<ActionResult> PostAsync(GrantItemDto grantItemDto)
        {
            var inventoryItem = await _repository.GetAsync(item => item.UserId == grantItemDto.UserId
                                                                   && item.CatalogItemId == grantItemDto.CatalogItemId);

            if (inventoryItem == null)
            {
                inventoryItem = grantItemDto.AsEntity();

                await _repository.CreateAsync(inventoryItem);
            }
            else
            {
                inventoryItem.Quantity += grantItemDto.Quantity;
                inventoryItem.AcquiredDate = DateTimeOffset.UtcNow;

                await _repository.UpdateAsync(inventoryItem);
            }

            return Ok();
        }
    }
}