using PlantCare.DTOs;
using PlantCare.Models;

namespace PlantCare.Services
{
    public interface IPlantService
    {

        // ميثود للبحث حسب الاسم
        Task<IEnumerable<PlantDto>> GetPlantsBySearchAsync(string name);

        // ميثود لجلب كل النباتات (مشان أول ما يفتح الصفحة)
        Task<IEnumerable<PlantDto>> GetAllPlantsAsync();

        Task<Plant?> GetPlantDetailsAsync(int id);
    }
}
