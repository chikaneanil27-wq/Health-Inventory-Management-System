using HIMSWebAPI.Models;

namespace HIMSWebAPI.Interface
{
    public interface IInventoryService
    {
        Task<IEnumerable<InventoryItem>> GetItemsAsync();
        Task<InventoryItem> GetItemAsync(int id);
        Task<Batch> AddBatchAsync(Batch batch);
        Task ReceivePurchaseOrderAsync(PurchaseOrder po);
        Task<IEnumerable<Batch>> GetExpiringBatchesAsync(DateTime before);
    }
}
