using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlantCare.DTOs;
using PlantCare.Models;
using PlantCare.Services;

namespace PlantCare.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlantsController : ControllerBase
    {

        private readonly IPlantService _plantService;

        public PlantsController(IPlantService plantService)
        {
            _plantService = plantService;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PlantDto>>> GetPlants([FromQuery] string? name)
        {
            IEnumerable<PlantDto> plants;

            if (string.IsNullOrWhiteSpace(name))
            {
                plants = await _plantService.GetAllPlantsAsync();
            }
            else
            {
                plants = await _plantService.GetPlantsBySearchAsync(name);
            }

            if (!plants.Any())
            {
                return NotFound("No plants found");
            }

            return Ok(plants);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PlantDetailsDto>> GetPlantDetails(int id)
        {
            // جلب النبتة مع النصائح من السيرفس
            var plant = await _plantService.GetPlantDetailsAsync(id);

            if (plant == null)
                return NotFound(new { message = "The Plant is not found!" });

            // تحويل الموديل إلى DTO يدوياً (Manual Mapping)
            var response = new PlantDetailsDto
            {
                PlantId = plant.PlantId,
                PlantName = plant.PlantName,
                Description = plant.Description,
                Watering_freq_days = plant.Watering_freq_days,
                Fertilizing_freq_days = plant.Fertilizing_freq_days,
                Light_requirement = plant.Light_requirement,
                Environment = plant.Environment,
                Humidity = plant.Humidity,
                Soil_depth_cm = plant.Soil_depth_cm,
                Pot_size_cm = plant.Pot_size_cm,
                Fertilizer_type = plant.Fertilizer_type,

                // تحويل النصائح من كلاس الداتابيز إلى كلاس الـ DTO
                Tips = plant.Tips.Select(t => new CareTipDto
                {
                    Condition = t.Condition,
                    Cause = t.Cause,
                    Solution = t.Solution
                }).ToList()
            };

            return Ok(response);
        }

    }
}
