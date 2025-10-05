using HIMSWebAPI.Data;
using HIMSWebAPI.Interface;
using HIMSWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HIMSWebAPI.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly AppDbContext _db;

        public InventoryService(AppDbContext appDbContext)
        {
            _db = appDbContext;
        }

        public async Task<IEnumerable<InventoryItem>> GetItemsAsync()
        {
            return await _db.InventoryItems.Include(i => i.Batches).ToListAsync();
        }

        public async Task<Batch> AddBatchAsync(Batch batch)
        {
            _db.Batches.Add(batch);
            await _db.SaveChangesAsync();
            return batch;
        }


        public async Task ReceivePurchaseOrderAsync(PurchaseOrder po)
        {
            // Basic implementation: add PO and map to batches (real logic may vary)
            _db.PurchaseOrders.Add(po);
            await _db.SaveChangesAsync();
        }


        public async Task<IEnumerable<Batch>> GetExpiringBatchesAsync(DateTime before)
        {
            return await _db.Batches.Include(b => b.InventoryItem)
            .Where(b => b.ExpiryDate <= before)
            .ToListAsync();
        }

        public Task<InventoryItem> GetItemAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
