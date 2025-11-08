using Microsoft.EntityFrameworkCore;
using NET1041_ASM.Models;

namespace NET1041_ASM.Services
{
    public class CartService : ICartService
    {
        private readonly ApplicationDbContext _dbContext;

        public CartService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Cart GetOrCreateCart(int userId)
        {
            var cart = _dbContext.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.FoodItem)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Combo)
                .FirstOrDefault(c => c.UserID == userId);

            if (cart == null)
            {
                cart = new Cart { UserID = userId };
                _dbContext.Carts.Add(cart);
                _dbContext.SaveChanges();
            }

            return cart;
        }

        public void AddToCart(int userId, int foodItemId, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than 0");

            var foodItem = _dbContext.FoodItems.Find(foodItemId)
                ?? throw new ArgumentException("Food item not found");

            var cart = GetOrCreateCart(userId);

            var existingItem = cart.CartItems.FirstOrDefault(ci => ci.FoodItemID == foodItemId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.CartItems.Add(new CartItem
                {
                    FoodItemID = foodItemId,
                    Quantity = quantity,
                    Price = foodItem.Price
                });
            }

            _dbContext.SaveChanges();
        }

        public void AddComboToCart(int userId, int comboId, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than 0");

            var combo = _dbContext.Combos.Find(comboId)
                ?? throw new ArgumentException("Combo not found");

            var cart = GetOrCreateCart(userId);

            var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ComboID == comboId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.CartItems.Add(new CartItem
                {
                    ComboID = comboId,
                    Quantity = quantity,
                    Price = combo.Price
                });
            }

            _dbContext.SaveChanges();
        }

        public Cart GetByUserID(int userId)
        {
            return _dbContext.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.FoodItem)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Combo)
                .FirstOrDefault(c => c.UserID == userId)
                ?? GetOrCreateCart(userId);
        }

        public void RemoveCartItem(int cartItemId)
        {
            var cartItem = _dbContext.CartItems.Find(cartItemId)
                ?? throw new KeyNotFoundException("Cart item not found");

            _dbContext.CartItems.Remove(cartItem);
            _dbContext.SaveChanges();
        }

        public void UpdateCartItemQuantity(int cartItemId, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than 0");

            var cartItem = _dbContext.CartItems
                .Include(ci => ci.FoodItem)
                .Include(ci => ci.Combo)
                .FirstOrDefault(ci => ci.CartItemID == cartItemId)
                ?? throw new KeyNotFoundException("Cart item not found");

            cartItem.Quantity = quantity;

            // Update price if it might have changed
            if (cartItem.FoodItem != null)
            {
                cartItem.Price = cartItem.FoodItem.Price;
            }
            else if (cartItem.Combo != null)
            {
                cartItem.Price = cartItem.Combo.Price;
            }

            _dbContext.SaveChanges();
        }

        public decimal CalculateCartTotal(int userId)
        {
            return _dbContext.Carts
                .Where(c => c.UserID == userId)
                .SelectMany(c => c.CartItems)
                .Sum(ci => ci.Quantity * ci.Price);
        }

        public int GetCartItemCount(int userId)
        {
            return _dbContext.Carts
                .Where(c => c.UserID == userId)
                .SelectMany(c => c.CartItems)
                .Sum(ci => ci.Quantity);
        }

        public void ClearCart(int userId)
        {
            var cart = GetByUserID(userId);
            _dbContext.CartItems.RemoveRange(cart.CartItems);
            _dbContext.SaveChanges();
        }
    }
}