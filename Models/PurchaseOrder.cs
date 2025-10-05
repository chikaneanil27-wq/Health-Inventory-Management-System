using System.ComponentModel.DataAnnotations;

namespace HIMSWebAPI.Models
{
    public class PurchaseOrder
    {
        public int Id { get; set; }
        [Required] 
        public int SupplierId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<PurchaseOrderLine> Lines { get; set; }


        public Supplier Supplier { get; set; }
    }


    public class PurchaseOrderLine
    {
        public int Id { get; set; }
        [Required] 
        public int PurchaseOrderId { get; set; }
        [Required] 
        public int InventoryItemId { get; set; }
        public int Quantity { get; set; }
        public string? Note { get; set; }


        public InventoryItem InventoryItem { get; set; }
    }
}
