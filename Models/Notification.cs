using System.ComponentModel.DataAnnotations;

namespace PlantCare.Models
{
    public class Notification
    {

        [Key]
        public int NotificationId { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int UserPlantId { get; set; }
        public UserPlant UserPlant { get; set; }

        public int CareScheduleId { get; set; }
        public CareSchedule CareSchedule { get; set; }

        public string Type { get; set; }

        public string Message { get; set; }

        public DateTime Scheduled_at { get; set; }

        public bool Is_sent { get; set; } = false;

        
    }
}
