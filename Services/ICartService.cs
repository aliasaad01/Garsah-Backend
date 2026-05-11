using PlantCare.DTOs;

namespace PlantCare.Services
{
    public interface ICartService
    {

        Task<CartDto> GetCartByUserIdAsync(int userId);
        Task AddToCartAsync(AddToCartDto dto);
        Task UpdateCartItemQuantityAsync(UpdateCartItemDto dto);
        Task RemoveCartItemAsync(int cartItemId);
        Task ClearCartAsync(int userId);
    }
}
