using AutoPartsMVC.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoPartsMVC.Models
{
    public class SupplyBatch
    {
        [Key]
        public int Id { get; set; }

        // Внешний ключ
        [ForeignKey("Supplier")]
        public int SupplierId { get; set; }

        // --- ВАЖНОЕ СВОЙСТВО (Навигационное) ---
        // Именно его использует Include(s => s.Supplier)
        public Supplier? Supplier { get; set; }
        // ----------------------------------------

        public DateTime Date { get; set; }
        public string Status { get; set; } = "";

        // Связь с позициями (одна поставка - много деталей)
        public ICollection<SupplyItem>? SupplyItems { get; set; }
    }
}