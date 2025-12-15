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
        private readonly IRepository<InventoryItem> _repository;

        public ItensController(IRepository<InventoryItem> repository)
        {
            _repository = repository;
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<IEnumerable<InventoryItemDto>>> GetAsync(Guid userId)
        {
            if (userId == Guid.Empty)
            {
                return BadRequest();
            }

            var itens = (await _repository.GetAllAsync(item => item.UserId == userId)).Select(item => item.AsDto());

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