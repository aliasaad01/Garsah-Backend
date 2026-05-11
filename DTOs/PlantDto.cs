

namespace PlantCare.DTOs
{
    public class PlantDto
    {

        public int PlantId { get; set; }

        public string PlantName { get; set; }

        public string Description { get; set; }

        public string? ImageUrl { get; set; }

        public int Watering_freq_days { get; set; }
        public int Fertilizing_freq_days { get; set; }

        public string Light_requirement { get; set; }
        public string Humidity { get; set; }
        public string Environment { get; set; }

        public int Soil_depth_cm { get; set; }
        public string Pot_size_cm { get; set; }
        public string Fertilizer_type { get; set; }
    }
}
