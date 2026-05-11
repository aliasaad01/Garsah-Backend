namespace PlantCare.DTOs
{
    public class TodayReminderDto
    {

        public int CareScheduleId { get; set; }
        public string PlantName { get; set; }
        public string TaskType { get; set; }  // watering / fertilizing
        public DateTime NextDueDate { get; set; }
        public string Status { get; set; }  // Due Today / Overdue

    }
}
