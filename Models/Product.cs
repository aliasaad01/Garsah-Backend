using System.ComponentModel.DataAnnotations;

namespace PlantCare.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        public string Name { get; set; }

        public decimal Price { get; set; }

        public string Category { get; set; }

        public int? PlantId { get; set; }

        public Plant Plant { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }


    }

}
