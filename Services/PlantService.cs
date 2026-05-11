using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using PlantCare.Data;
using PlantCare.DTOs;
using PlantCare.Models;

namespace PlantCare.Services
{
    public class PlantService :IPlantService
    {

        private readonly AppDbContext _context;

        public PlantService(AppDbContext context)
        {
            _context = context;
        }
        //public async Task<IEnumerable<Plant>> GetPlantsBySearchAsync(string name)
        //{
        //    if (string.IsNullOrWhiteSpace(name))
        //        return await GetAllPlantsAsync();

        //    // المنطق: ابحث عن الأسماء اللي بتبدأ بـ (name) 
        //    // الـ SQL Server بكون Case-insensitive تلقائياً بس ToLower أضمن برمجياً
        //    return await _context.Plants
        //        .Where(p => p.PlantName.ToLower().StartsWith(name.ToLower()))
        //        .OrderBy(p => p.PlantName) // ترتيب أبجدي مشان الشكل يكون مرتب
        //        .Take(15) // بنرجع بس 15 نتيجة مشان الأداء
        //        .ToListAsync();
        //}

        // تأكد من تغيير النوع المرتجع في الـ Interface أيضاً ليكون IEnumerable<PlantResponseDto>

        public async Task<IEnumerable<PlantDto>> GetPlantsBySearchAsync(string name)
        {
            var query = _context.Plants.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                // البحث عن النباتات التي تبدأ بالاسم المدخل
                // query = query.Where(p => p.PlantName.ToLower().StartsWith(name.ToLower()));
                query = query.Where(p => p.PlantName.Contains(name));

            }

            return await query
                .OrderBy(p => p.PlantName)
                .Take(15)
                .Select(p => new PlantDto // هنا نقوم بتحديد الحقول التي نريدها فقط
                {
                    PlantId = p.PlantId,
                    PlantName = p.PlantName,
                    Description = p.Description,
                    Watering_freq_days = p.Watering_freq_days,
                    Fertilizing_freq_days = p.Fertilizing_freq_days,
                    Light_requirement = p.Light_requirement,
                    Environment = p.Environment,
                    Humidity=p.Humidity,
                    Soil_depth_cm=p.Soil_depth_cm,
                    Pot_size_cm=p.Pot_size_cm,
                    Fertilizer_type=p.Fertilizer_type,
                    ImageUrl = p.ImageUrl


                    // لاحظ أننا لم نضف UserPlants أو Products أو Tips، لذا لن تظهر في الـ Swagger
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<PlantDto>> GetAllPlantsAsync()
        {
            return await _context.Plants
                .OrderBy(p => p.PlantName)
                .Select(p => new PlantDto
                {
                    PlantId = p.PlantId,
                    PlantName = p.PlantName,
                    Description = p.Description,
                    Watering_freq_days = p.Watering_freq_days,
                    Fertilizing_freq_days = p.Fertilizing_freq_days,
                    Light_requirement = p.Light_requirement,
                    Environment = p.Environment,
                    Humidity = p.Humidity,
                    Soil_depth_cm = p.Soil_depth_cm,
                    Pot_size_cm = p.Pot_size_cm,
                    Fertilizer_type = p.Fertilizer_type,
                    ImageUrl = p.ImageUrl
                })
                .ToListAsync();
        }

        public async Task<Plant?> GetPlantDetailsAsync(int id)
        {

            return await _context.Plants
                .Include(p => p.Tips) // جلب النصائح المرتبطة من الداتابيز
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PlantId == id);
        }

    }
}
