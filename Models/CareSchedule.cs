using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlantCare.Models
{
    public class CareSchedule
    {

        [Key]
        public int CareScheduleId { get; set; }

        [ForeignKey("UserPlant")]
        public int UserPlantId { get; set; }

        public string TaskType { get; set; } // watering, fertilizing

        public int Frequency_days { get; set; }

        public DateTime Last_performed_date { get; set; }

        public DateTime Next_due_date { get; set; }

        public UserPlant UserPlant { get; set; }

        public ICollection<TaskLog> TaskLogs { get; set; }
        public ICollection<Notification> Notifications { get; set; }

    }
}
