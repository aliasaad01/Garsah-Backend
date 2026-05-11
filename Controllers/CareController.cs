using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlantCare.DTOs;
using PlantCare.Services;
using System.Security.Claims;

namespace PlantCare.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CareController : ControllerBase
    {

        private readonly ICareService _careService;

        public CareController(ICareService careService)
        {
            _careService = careService;
        }

        [HttpPost("perform")]
        public async Task<IActionResult> PerformTask([FromBody] PerformTaskDto dto)
        {
            await _careService.PerformTaskAsync(dto);
            return Ok("Task is done");
        }



        [Authorize]
        [HttpGet("today-reminders")]
        public async Task<IActionResult> GetTodayReminders()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return Unauthorized();
            int userId = int.Parse(userIdClaim);

            var result = await _careService.GetTodayRemindersAsync(userId);
            return Ok(result);
        }

        [HttpGet("debug/all")]
        public async Task<IActionResult> DebugAll()
        {
            var result = await _careService.DebugGetAllCareSchedules();
            return Ok(result);
        }
    }
}
