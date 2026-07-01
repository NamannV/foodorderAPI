using System.ComponentModel.DataAnnotations;

namespace FoodOrderAPI.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        public int FoodId { get; set; }

        [Range(1, 20)]
        public int Quantity { get; set; }
    }
}