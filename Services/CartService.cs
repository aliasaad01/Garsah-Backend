using Microsoft.EntityFrameworkCore;
using PlantCare.Data;
using PlantCare.DTOs;
using PlantCare.Models;

namespace PlantCare.Services
{
    public class CartService:ICartService
    {
        private readonly AppDbContext _context;

        public CartService(AppDbContext context)
        {
            _context = context;
        }


        // الحصول على سلة المستخدم (مع كل العناصر والمنتجات)
        public async Task<CartDto> GetCartByUserIdAsync(int userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                // إذا لم توجد سلة، ننشئ واحدة
                cart = new Cart { UserId = userId };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            var items = cart.CartItems.Select(ci => new CartItemDto
            {
                CartItemId = ci.CartItemId,
                ProductId = ci.ProductId,
                ProductName = ci.Product.Name,
                Price = ci.Product.Price,
                Quantity = ci.Quantity,
                TotalPrice = ci.Quantity * ci.Product.Price
            }).ToList();

            return new CartDto
            {
                CartId = cart.CartId,
                Items = items,
                GrandTotal = items.Sum(i => i.TotalPrice)
            };
        }

        // إضافة منتج إلى السلة (إذا موجود نزيد الكمية)
        public async Task AddToCartAsync(AddToCartDto dto)
        {
            // 1. الحصول على السلة (أو إنشاؤها)
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == dto.UserId);

            if (cart == null)
            {
                cart = new Cart { UserId = dto.UserId };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();

                cart.CartItems = new List<CartItem>();
            }

            // 2. هل المنتج موجود بالفعل في السلة؟
            var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == dto.ProductId);

            if (existingItem != null)
            {
                // إذا موجود، نزيد الكمية
                existingItem.Quantity += dto.Quantity;
            }
            else
            {
                // غير موجود: نضيف عنصر جديد
                var cartItem = new CartItem
                {
                    CartId = cart.CartId,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity
                };
                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();
        }

        // تعديل كمية عنصر معين في السلة
        public async Task UpdateCartItemQuantityAsync(UpdateCartItemDto dto)
        {
            var cartItem = await _context.CartItems.FindAsync(dto.CartItemId);
            if (cartItem == null)
                throw new Exception("Cart item not found");

            if (dto.Quantity <= 0)
            {
                // إذا الكمية 0 أو أقل، نحذف العنصر
                _context.CartItems.Remove(cartItem);
            }
            else
            {
                cartItem.Quantity = dto.Quantity;
            }

            await _context.SaveChangesAsync();
        }


        // حذف عنصر معين من السلة
        public async Task RemoveCartItemAsync(int cartItemId)
        {
            var cartItem = await _context.CartItems.FindAsync(cartItemId);
            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
            }
        }

        // تفريغ السلة بالكامل (بعد إتمام الطلب)
        public async Task ClearCartAsync(int userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);
            if (cart != null)
            {
                _context.CartItems.RemoveRange(cart.CartItems);
                await _context.SaveChangesAsync();
            }
        }
    }
}
