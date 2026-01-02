using AutoPartsMVC.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoPartsMVC.Models
{
    public class SparePart
    {
        [Key]
        public int Id { get; set; }

        public string Article { get; set; } = "";
        public string Name { get; set; } = "";
        public string Manufacturer { get; set; } = "";

        [Column(TypeName = "decimal(18,2)")]
        public decimal PurchasePrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SalePrice { get; set; }

        // Навигационное свойство (не обязательно, но полезно)
        public ICollection<SupplyItem>? SupplyItems { get; set; }
    }
}