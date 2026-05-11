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
    public class CartController : ControllerBase
    {

        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        // GET: api/cart (عرض سلة المستخدم الحالي)
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return Unauthorized();
            int userId = int.Parse(userIdClaim);

            var cart = await _cartService.GetCartByUserIdAsync(userId);
            return Ok(cart);
        }


        // POST: api/cart/add
        [Authorize]
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
        {
            if (dto.Quantity <= 0)
                return BadRequest("Quantity must be greater than zero.");

            // استخراج userId من التوكن وتعيينه في الـ DTO
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return Unauthorized();
            dto.UserId = int.Parse(userIdClaim);

            await _cartService.AddToCartAsync(dto);
            return Ok(new { message = "Item added to cart successfully." });
        }

        // PUT: api/cart/update
        [Authorize]
        [HttpPut("update")]
        public async Task<IActionResult> UpdateCartItem([FromBody] UpdateCartItemDto dto)
        {
            await _cartService.UpdateCartItemQuantityAsync(dto);
            return Ok(new { message = "Cart item updated successfully." });
        }


        // DELETE: api/cart/remove/{cartItemId}
        [Authorize]
        [HttpDelete("remove/{cartItemId}")]
        public async Task<IActionResult> RemoveCartItem(int cartItemId)
        {
            await _cartService.RemoveCartItemAsync(cartItemId);
            return Ok(new { message = "Item removed from cart." });
        }

        // DELETE: api/cart/clear
        [Authorize]
        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return Unauthorized();
            int userId = int.Parse(userIdClaim);

            await _cartService.ClearCartAsync(userId);
            return Ok(new { message = "Cart cleared successfully." });
        }
    }
}
