using System.ComponentModel.DataAnnotations;

namespace PlantCare.Models
{
    public class Order
    {

        [Key]
        public int OrderId { get; set; }

        public int UserId { get; set; }

        public DateTime Order_date { get; set; }

        public string Status { get; set; } = "Delivered";

        public User User { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }
    }
}
