using PlantCare.DTOs;

namespace PlantCare.Services
{
    public interface IStoreService
    {
        Task<List<ProductStoreDto>> GetProductsAsync();
    }
}
