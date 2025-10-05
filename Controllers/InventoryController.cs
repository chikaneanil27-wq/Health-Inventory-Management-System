using HIMSWebAPI.Models;
using HIMSWebAPI.Interface;
using Microsoft.AspNetCore.Mvc;

namespace HIMSWebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/inventory")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _svc;
        public InventoryController(IInventoryService svc) { _svc = svc; }


        [HttpGet]
        public async Task<IActionResult> GetItems() => Ok(await _svc.GetItemsAsync());


        [HttpGet("{id}")]
        public async Task<IActionResult> GetItem(int id)
        {
            var item = await _svc.GetItemAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }


        [HttpPost("batch")]
        public async Task<IActionResult> AddBatch([FromBody] Batch batch)
        {
            var added = await _svc.AddBatchAsync(batch);
            return CreatedAtAction(nameof(GetItem), new { id = added.InventoryItemId }, added);
        }


        [HttpGet("expiring")]
        public async Task<IActionResult> Expiring([FromQuery] DateTime before) => Ok(await _svc.GetExpiringBatchesAsync(before));


        [HttpPost("receive-po")]
        public async Task<IActionResult> ReceivePo([FromBody] PurchaseOrder po)
        {
            await _svc.ReceivePurchaseOrderAsync(po);
            return Ok();
        }
    }
}
