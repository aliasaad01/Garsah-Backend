using Microsoft.EntityFrameworkCore;
using PlantCare.Data;
using PlantCare.DTOs;
using PlantCare.Models;

namespace PlantCare.Services
{
    public class UserPlantService
    {

        private readonly AppDbContext _context;

        public UserPlantService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UserPlant> AddUserPlant(AddUserPlantDto dto)
        {
          

            var userPlant = new UserPlant
            {
                UserId = dto.UserId,
                PlantId = dto.PlantId,
                Planting_date = dto.Planting_date,
                Current_pot_size = dto.Current_pot_size,
                LastCare_date = DateTime.Now // نعبيها تلقائياً كما فعلت
            };

            // 2. نضيف النبات
            _context.UserPlants.Add(userPlant);
            await _context.SaveChangesAsync();

            // 3. ننشئ جدول العناية
            var care = new CareSchedule
            {
               
                UserPlantId = userPlant.UserPlantId,
                TaskType = "Watering",
                Frequency_days = 2, // مبدئياً
                Last_performed_date = DateTime.Now,
                Next_due_date = DateTime.Now.AddDays(2)
            };

            _context.CareSchedules.Add(care);
            await _context.SaveChangesAsync();

            return userPlant;
        }
    }
}
