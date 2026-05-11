using Microsoft.EntityFrameworkCore;
using PlantCare.Data;
using PlantCare.DTOs;
using PlantCare.Models;

namespace PlantCare.Services
{
    public class OrderService:IOrderService
    {

        private readonly IUserPlantService _userPlantService;
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context,IUserPlantService userPlantService)
        {
            _context = context;
            _userPlantService = userPlantService;


        }

        //confirm order
        public async Task<Order> CreateOrderFromCartAsync(CreateOrderFromCartDto dto)
        {
            // 1. جلب السلة مع العناصر والمنتجات والمعلومات
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                        .ThenInclude(p => p.Plant)
                .FirstOrDefaultAsync(c => c.UserId == dto.UserId);

            if (cart == null || !cart.CartItems.Any())
                throw new Exception("Cart is empty");

            // 2. إنشاء Order وحفظه فوراً (لأخذ OrderId)
            var order = new Order
            {
                UserId = dto.UserId,
                Order_date = DateTime.Now,
                Status = "Delivered"
            };
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();   // ✅ يتم حفظ Order الآن

            // 3. إضافة OrderItems
            foreach (var cartItem in cart.CartItems)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.OrderId,
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity,
                    Price = cartItem.Product.Price
                };
                _context.OrderItems.Add(orderItem);
            }
            await _context.SaveChangesAsync();   //  حفظ OrderItems

            // 4. إضافة النباتات إلى الحديقة (لكل منتج من نوع Plant)
            foreach (var cartItem in cart.CartItems.Where(ci => ci.Product.PlantId.HasValue))
            {
                for (int i = 0; i < cartItem.Quantity; i++)
                {
                    var addPlantDto = new AddUserPlantDto
                    {
                        UserId = dto.UserId,
                        PlantId = cartItem.Product.PlantId.Value,
                        Planting_date = DateTime.Now,
                        Current_pot_size = dto.Current_pot_size ?? "Medium"
                    };
                    // هذه الدالة تحفظ داخلياً (بترانزكشن خاص)
                    await _userPlantService.AddUserPlant(addPlantDto);
                }
            }

            // 5. تفريغ السلة
            _context.CartItems.RemoveRange(cart.CartItems);
            await _context.SaveChangesAsync();   //  مسح عناصر السلة

            return order;
        }



        public async Task<List<OrderHistoryDto>> GetUserOrdersAsync(int userId)
        {
            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.Order_date)
                .ToListAsync();

            return orders.Select(o => new OrderHistoryDto
            {
                OrderId = o.OrderId,
                OrderDate = o.Order_date,
                Status = o.Status,
                Items = o.OrderItems.Select(oi => new OrderItemHistoryDto
                {
                    ProductName = oi.Product.Name,
                    Quantity = oi.Quantity,
                    Price = oi.Price,
                    TotalPrice = oi.Quantity * oi.Price
                }).ToList(),
                TotalAmount = o.OrderItems.Sum(oi => oi.Quantity * oi.Price)
            }).ToList();
        }

    }
}
