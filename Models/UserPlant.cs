
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlantCare.Models
{
    public class UserPlant
    {


        [Key]
        public int UserPlantId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        [ForeignKey("Plant")]
        public int PlantId { get; set; }

        public DateTime Planting_date { get; set; }
        public string Current_pot_size { get; set; }
        public DateTime LastCare_date { get; set; }

        // Navigation
        public User User { get; set; }
        public Plant Plant { get; set; }

        public ICollection<CareSchedule> CareSchedules { get; set; }
        public ICollection<Notification> Notifications { get; set; }


    }
}
