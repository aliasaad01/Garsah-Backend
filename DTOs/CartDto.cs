namespace PlantCare.DTOs
{
    public class CartDto
    {
        public int CartId { get; set; }
        public List<CartItemDto> Items { get; set; }
        public decimal GrandTotal { get; set; }

    }
}
