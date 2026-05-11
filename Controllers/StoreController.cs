using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlantCare.Services;

namespace PlantCare.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StoreController : ControllerBase
    {

        private readonly IStoreService _storeService;

        public StoreController(IStoreService storeService)
        {
            _storeService = storeService;
        }

        [HttpGet("Products")]
        public async Task<IActionResult> GetProducts()
        {

            var Products = await _storeService.GetProductsAsync();
            return Ok(Products);
        }
    }
}
