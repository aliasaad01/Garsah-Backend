using Microsoft.EntityFrameworkCore;
using PlantCare.Data;
using PlantCare.DTOs;
using PlantCare.Models;

namespace PlantCare.Services
{
    public class UserPlantService:IUserPlantService
    {

        private readonly AppDbContext _context;

        public UserPlantService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UserPlant> AddUserPlant(AddUserPlantDto dto)
        {

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var user = await _context.Users.FindAsync(dto.UserId);
                if (user == null)
                    throw new Exception("User not found");

                var plant = await _context.Plants.FindAsync(dto.PlantId);
                if (plant == null)
                    throw new Exception("Plant not found");

                var userPlant = new UserPlant
                {
                    UserId = dto.UserId,
                    PlantId = dto.PlantId,
                    Planting_date = dto.Planting_date,
                    Current_pot_size = dto.Current_pot_size,
                    LastCare_date = DateTime.Now
                };

                

                var watering = new CareSchedule
                {
                    UserPlant = userPlant, //  مهم بدل ID لانه ما تانشا
                    TaskType = "Watering",
                    Frequency_days = plant.Watering_freq_days,
                    Last_performed_date = DateTime.Now,
                    Next_due_date = DateTime.Now.AddDays(plant.Watering_freq_days)
                };

                var fertilizing = new CareSchedule
                {
                    UserPlant = userPlant,
                    TaskType = "Fertilizing",
                    Frequency_days = plant.Fertilizing_freq_days,
                    Last_performed_date = DateTime.Now,
                    Next_due_date = DateTime.Now.AddDays(plant.Fertilizing_freq_days)
                };
              

                var notifications = new List<Notification>
                {
                 new Notification
                 {
                    UserId = dto.UserId,
                    UserPlant = userPlant,
                    CareSchedule = watering, // <--- التعديل الجوهري هنا: نربط بالكائن نفسه
                    Type = "Watering",
                    Message = "Watering time for the plant",
                    Scheduled_at = watering.Next_due_date,
                    Is_sent = false

                 },
                  new Notification
                  {
                    UserId = dto.UserId,
                    UserPlant = userPlant,
                    CareSchedule = fertilizing, // <--- نربط بكائن التسميد
                    Type = "Fertilizing",
                    Message = "Plant fertilization time",
                    Scheduled_at = fertilizing.Next_due_date,
                    Is_sent = false
                  }
                };

                _context.UserPlants.Add(userPlant);
                _context.CareSchedules.AddRange(watering, fertilizing);
                _context.Notifications.AddRange(notifications);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return userPlant;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }


        }

        public async Task<bool> RemoveFromGardenAsync(int userPlantId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var userPlant = await _context.UserPlants.FindAsync(userPlantId);

                if (userPlant == null)
                    return false;

                // 1. جلب CareSchedule IDs
                var scheduleIds = await _context.CareSchedules
                    .Where(cs => cs.UserPlantId == userPlantId)
                    .Select(cs => cs.CareScheduleId)
                    .ToListAsync();

                // 2. حذف TaskLogs
                var logs = _context.TaskLogs
                    .Where(tl => scheduleIds.Contains(tl.CareScheduleId));
                _context.TaskLogs.RemoveRange(logs);

                // 3. حذف Notifications
                var notifications = _context.Notifications
                    .Where(n => n.UserPlantId == userPlantId);
                _context.Notifications.RemoveRange(notifications);

                // 4. حذف CareSchedules
                var schedules = _context.CareSchedules
                    .Where(cs => cs.UserPlantId == userPlantId);
                _context.CareSchedules.RemoveRange(schedules);

                // 5. حذف UserPlant
                _context.UserPlants.Remove(userPlant);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        public async Task<List<object>> GetUserGarden(int userId)
        {
            var data = await _context.UserPlants.AsNoTracking()
                .Where(up => up.UserId == userId)
                .Include(up => up.Plant)
                .Include(up => up.CareSchedules)
                .Select(up => new
                {
                    up.UserPlantId,
                    ProductId = up.PlantId, 
                    PlantName = up.Plant.PlantName,
                    ImageUrl = up.Plant.ImageUrl,
                    up.Planting_date,
                    CareSchedules = up.CareSchedules.Select(cs => new
                    {
                        cs.CareScheduleId,
                        cs.TaskType,
                        cs.Next_due_date,
                        cs.Frequency_days
                    })
                })
                .ToListAsync();

            return data.Cast<object>().ToList();
        }
    }
}
