

namespace PlantCare.DTOs
{
    public class AddUserPlantDto
    {

        public int UserId { get; set; }
        public int PlantId { get; set; }
        public DateTime Planting_date { get; set; }
        public string Current_pot_size { get; set; }
    }
}
