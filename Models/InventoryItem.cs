using System.ComponentModel.DataAnnotations;

namespace HIMSWebAPI.Models
{
    public class InventoryItem
    {
        public int Id { get; set; }
        [Required] 
        public string Name { get; set; }
        public string? Unit { get; set; }
        public int ReorderLevel { get; set; }

        public ICollection<Batch> Batches { get; set; }
    }
}
