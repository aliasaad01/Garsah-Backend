using Microsoft.EntityFrameworkCore;
using PlantCare.Data;
using PlantCare.DTOs;

namespace PlantCare.Services
{
    public class StoreService : IStoreService
    {
        private readonly AppDbContext _context;

        public StoreService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductStoreDto>> GetProductsAsync()
        {

            var Products = await _context.Products.
                Include(p => p.Plant).Select(p => new ProductStoreDto
                {
                    ProductId=p.ProductId,
                    Name=p.Name,
                    Price=p.Price,
                    Category=p.Category,
                    PlantName=p.Plant!=null ? p.Plant.PlantName:"",
                    ImageUrl = p.Plant != null ? p.Plant.ImageUrl : null

                }).ToListAsync();

            return Products;
        }
    }
}
