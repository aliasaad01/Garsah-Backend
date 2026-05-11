using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlantCare.DTOs;
using PlantCare.Models;
using PlantCare.Services;
using System.Security.Claims;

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


        [Authorize]
        [HttpPost("add-to-garden")]
        public async Task<IActionResult> AddToGarden([FromBody] AddUserPlantDto dto)
        {
            try
            {
                // استخراج userId من التوكن
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userIdClaim == null) return Unauthorized();
                dto.UserId = int.Parse(userIdClaim);

                var result = await _service.AddUserPlant(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("remove/{userPlantId}")]
        public async Task<IActionResult> RemoveFromGarden(int userPlantId)
        {
            var result = await _service.RemoveFromGardenAsync(userPlantId);

            if (!result)
                return NotFound(new { message = "The plant is not found!" });

            return Ok(new { message = "The plant has successfully removed " });
        }


        [Authorize]
        [HttpGet("my-garden")]
        public async Task<IActionResult> GetMyGarden()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return Unauthorized();
            int userId = int.Parse(userIdClaim);

            var garden = await _service.GetUserGarden(userId);
            return Ok(garden);
        }
    }
}
