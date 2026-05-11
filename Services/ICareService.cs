using PlantCare.DTOs;

namespace PlantCare.Services
{
    public interface ICareService
    {
        Task PerformTaskAsync(PerformTaskDto dto);
        Task<List<TodayReminderDto>> GetTodayRemindersAsync(int userId);

        Task<object> DebugGetAllCareSchedules();
    }
}
