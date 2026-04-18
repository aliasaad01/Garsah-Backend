using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlantCare.Models
{
    public class TaskLog
    {

        [Key]
        public int LogId { get; set; }

        [ForeignKey("CareSchedule")]
        public int CareScheduleId { get; set; }
        public CareSchedule CareSchedule { get; set; }

        public string TaskType { get; set; }
        public DateTime Performed_at { get; set; }

        public string? Notes { get; set; }



       


    }
}
