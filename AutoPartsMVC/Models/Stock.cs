using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoPartsMVC.Models
{
    public class Stock
    {
        [Key]
        public int Id { get; set; }
        public int SparePartId { get; set; }
        public int Quantity { get; set; }
        public string Location { get; set; }
    }
}