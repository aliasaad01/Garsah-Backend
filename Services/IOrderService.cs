using PlantCare.DTOs;
using PlantCare.Models;

namespace PlantCare.Services
{
    public interface IOrderService
    {
        Task<Order> CreateOrderFromCartAsync(CreateOrderFromCartDto dto);
        Task<List<OrderHistoryDto>> GetUserOrdersAsync(int userId);
    }
}
