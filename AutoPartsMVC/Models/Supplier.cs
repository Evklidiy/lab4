using System.ComponentModel.DataAnnotations;

namespace AutoPartsMVC.Models
{
    public class Supplier
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = "";
        public string Contacts { get; set; } = "";
        public int Rating { get; set; }

        // Связь с поставками (один поставщик - много поставок)
        public ICollection<SupplyBatch>? SupplyBatches { get; set; }
    }
}