using Microsoft.AspNetCore.Mvc;

using Play.Common.Repositories;
using Play.Inventory.Api.Entities;
using Play.Inventory.Api.Mappers;

namespace Play.Inventory.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItensController : ControllerBase
    {
        private readonly IRepository<InventoryItem> _inventoryRepository;
        private readonly IRepository<CatalogItem> _catalogRepository;

        public ItensController(IRepository<InventoryItem> inventoryRepository, IRepository<CatalogItem> catalogRepository)
        {
            _inventoryRepository = inventoryRepository;
            _catalogRepository = catalogRepository;
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<IEnumerable<InventoryItemDto>>> GetAsync(Guid userId)
        {
            if (userId == Guid.Empty)
            {
                return BadRequest();
            }

            var inventoryItemEntities = await _inventoryRepository.GetAllAsync(item => item.UserId == userId);
            if (inventoryItemEntities == null || inventoryItemEntities.Count == 0)
            {
                return NotFound();
            }

            var itemIds = inventoryItemEntities.Select(item => item.CatalogItemId);
            var catalogItemEntities = await _catalogRepository.GetAllAsync(item => itemIds.Contains(item.Id));

            var inventoryItemDtos = inventoryItemEntities.Select(inventoryItem =>
            {
                var catalogItem = catalogItemEntities.Single(catalogItem => catalogItem.Id == inventoryItem.CatalogItemId);
                return inventoryItem.AsDto(catalogItem.Name, catalogItem.Description);
            });

            return Ok(inventoryItemDtos);
        }

        [HttpPost]
        public async Task<ActionResult> PostAsync(GrantItemDto grantItemDto)
        {
            var inventoryItem = await _inventoryRepository.GetAsync(item => item.UserId == grantItemDto.UserId
                                                                   && item.CatalogItemId == grantItemDto.CatalogItemId);

            if (inventoryItem == null)
            {
                inventoryItem = grantItemDto.AsEntity();

                await _inventoryRepository.CreateAsync(inventoryItem);
            }
            else
            {
                inventoryItem.Quantity += grantItemDto.Quantity;
                inventoryItem.AcquiredDate = DateTimeOffset.UtcNow;

                await _inventoryRepository.UpdateAsync(inventoryItem);
            }

            return Ok();
        }
    }
}