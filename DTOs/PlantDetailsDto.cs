namespace PlantCare.DTOs
{
    public class PlantDetailsDto:PlantDto
    {
        public List<CareTipDto> Tips { get; set; } = new List<CareTipDto>();

    }
}
