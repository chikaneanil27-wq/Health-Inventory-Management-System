using System.ComponentModel.DataAnnotations;

namespace HIMSWebAPI.Models
{
    public class Batch
    {
        public int Id { get; set; }
        [Required] 
        public int InventoryItemId { get; set; }
        [Required] 
        public string BatchNumber { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int Quantity { get; set; }


        public InventoryItem InventoryItem { get; set; }
    }
}
