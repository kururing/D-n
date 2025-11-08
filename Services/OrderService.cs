using Microsoft.EntityFrameworkCore;
using NET1041_ASM.Models;

namespace NET1041_ASM.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _dbContext;

        public OrderService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int CreateOrder(int userId)
{
    // Load the cart with items
    var cart = _dbContext.Carts
        .Include(c => c.CartItems)
            .ThenInclude(ci => ci.FoodItem)
        .Include(c => c.CartItems)
            .ThenInclude(ci => ci.Combo)
        .FirstOrDefault(c => c.UserID == userId);

    if (cart == null || cart.CartItems == null || !cart.CartItems.Any())
    {
        throw new InvalidOperationException("Cannot create an order: Cart is empty.");
    }

    // Calculate total
    decimal total = cart.CartItems.Sum(ci => ci.Price * ci.Quantity);

    // Create the order
    var order = new Order
    {
        UserID = userId,
        OrderTime = DateTime.Now,
        TotalAmount = total,
        Status = OrderStatus.Pending,
        OrderDetails = cart.CartItems.Select(ci => new OrderDetail
        {
            FoodItemID = ci.FoodItemID,
            ComboID = ci.ComboID,
            Quantity = ci.Quantity,
            Price = ci.Price
        }).ToList()
    };

    _dbContext.Orders.Add(order);
    _dbContext.SaveChanges();

    // Clear the cart after order creation
    _dbContext.CartItems.RemoveRange(cart.CartItems);
    _dbContext.SaveChanges();

    return order.OrderID;
}

        public Order GetOrderDetails(int id)
        {
            return _dbContext.Orders
                .Include(o => o.User) // This ensures User is loaded
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.FoodItem)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Combo)
                .FirstOrDefault(o => o.OrderID == id);
        }

        public List<Order> GetOrderHistory(int userId)
        {
            return _dbContext.Orders
                .Where(o => o.UserID == userId)
                .OrderByDescending(o => o.OrderTime)
                .ToList();
        }

        public void CancelOrder(int orderId)
        {
            var order = _dbContext.Orders.FirstOrDefault(o => o.OrderID == orderId);

            if (order == null)
            {
                throw new KeyNotFoundException("Order not found.");
            }

            if (order.Status != OrderStatus.Pending)
            {
                throw new InvalidOperationException("Only pending orders can be cancelled.");
            }

            order.Status = OrderStatus.Cancelled;
            _dbContext.SaveChanges();
        }
    }
}
