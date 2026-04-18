using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlantCare.DTOs;
using PlantCare.Models;
using PlantCare.Services;

namespace PlantCare.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserPlantsController : ControllerBase
    {


        private readonly UserPlantService _service;

        public UserPlantsController(UserPlantService service)
        {
            _service = service;
        }


        [HttpPost]
        public async Task<IActionResult> PostUserPlant([FromBody] AddUserPlantDto userPlantDto)
        {
            // التحقق من صحة البيانات
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _service.AddUserPlant(userPlantDto);
            return Ok(result);
        }

    }
}
