using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoPartsMVC.Models
{
    public class Sale
    {
        [Key]
        public int Id { get; set; }
        public string ClientName { get; set; }
        public string CarModel { get; set; }
        public DateTime Date { get; set; }
    }
}