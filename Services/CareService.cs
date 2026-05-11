using Microsoft.EntityFrameworkCore;
using PlantCare.Data;
using PlantCare.DTOs;
using PlantCare.Models;

namespace PlantCare.Services
{
    public class CareService:ICareService
    {
        private readonly AppDbContext _context;

        public CareService(AppDbContext context)
        {
            _context = context;
        }


        //when user check i will take CareScheduleId then i  will update everything
        public async Task PerformTaskAsync(PerformTaskDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
      
            try
            {
                var schedule = await _context.CareSchedules
                    .Include(c => c.UserPlant)
                    .FirstOrDefaultAsync(c => c.CareScheduleId == dto.CareScheduleId);

                if (schedule == null)
                    throw new Exception("Schedule not found");

                // هون بمنع المستخدم انو يانجز المهمة اذا ما صار وقتها 
                // if (DateTime.Now < schedule.Next_due_date)
                // {
                //     throw new InvalidOperationException("Too early to perform this task");
                // }

                // 1. Log
                var log = new TaskLog
                {
                    CareScheduleId = schedule.CareScheduleId,
                    TaskType = schedule.TaskType,
                    Performed_at = DateTime.Now,
                    Notes = "Done"
                };

                _context.TaskLogs.Add(log);

                // 2. Update schedule
                schedule.Last_performed_date = DateTime.Now;
                schedule.Next_due_date = DateTime.Now.AddDays(schedule.Frequency_days);

                // 3. Notification
                var notification = new Notification
                {
                    UserId = schedule.UserPlant.UserId,
                    UserPlantId = schedule.UserPlantId,
                    CareScheduleId = schedule.CareScheduleId,
                    Type = "TaskCompleted",
                    Message = $"  {schedule.TaskType} is done",
                    Scheduled_at = DateTime.Now,
                    Is_sent = true
                };

                _context.Notifications.Add(notification);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

  

        // to get careSchedule

        public async Task<List<TodayReminderDto>> GetTodayRemindersAsync(int userId)
        {
            var today = DateTime.Now.Date;
            var futureLimit = today.AddDays(7);  // أسبوع قادم

            var reminders = await _context.CareSchedules
                .Include(c => c.UserPlant)
                    .ThenInclude(up => up.Plant)
                .Where(c => c.UserPlant.UserId == userId &&
                            c.Next_due_date.Date <= futureLimit)
                .Select(c => new TodayReminderDto
                {
                    CareScheduleId = c.CareScheduleId,
                    PlantName = c.UserPlant.Plant.PlantName,
                    TaskType = c.TaskType,
                    NextDueDate = c.Next_due_date,
                    Status = c.Next_due_date.Date == today ? "Due Today" :
                             c.Next_due_date.Date < today ? "Overdue" : "Upcoming"
                })
                .ToListAsync();

            return reminders;
        }
        
        //Get all care schedule for test 
        
        public async Task<object> DebugGetAllCareSchedules()
        {
            var all = await _context.CareSchedules
                .Include(c => c.UserPlant)
                    .ThenInclude(up => up.Plant)
                .Select(c => new {
                    c.CareScheduleId,
                    c.UserPlantId,
                    UserId = c.UserPlant.UserId,   // تأكد من اسم الحقل
                    PlantName = c.UserPlant.Plant.PlantName,
                    c.TaskType,
                    c.Next_due_date
                })
                .ToListAsync();
            return all;
        }

    }

}
