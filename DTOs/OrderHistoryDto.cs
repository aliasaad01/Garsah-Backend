namespace PlantCare.DTOs
{
    public class OrderHistoryDto
    {

        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public List<OrderItemHistoryDto> Items { get; set; }
        public decimal TotalAmount { get; set; }
    }
    public class OrderItemHistoryDto
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
