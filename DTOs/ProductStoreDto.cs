namespace PlantCare.DTOs
{
    public class ProductStoreDto
    {

        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public string PlantName { get; set; }
        public string? ImageUrl { get; set; }
    }
}
