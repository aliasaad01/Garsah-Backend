using PlantCare.DTOs;
using PlantCare.Models;

namespace PlantCare.Services
{
    public interface IUserPlantService
    {

        Task<UserPlant> AddUserPlant(AddUserPlantDto Dto);
    }
}
