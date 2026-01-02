using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoPartsMVC.Models
{
    public class SupplyItem
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("SupplyBatch")]
        public int SupplyBatchId { get; set; }
        public SupplyBatch? SupplyBatch { get; set; }

        [ForeignKey("SparePart")]
        public int SparePartId { get; set; }
        public SparePart? SparePart { get; set; }

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PurchasePrice { get; set; }
    }
}