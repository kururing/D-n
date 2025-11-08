using NET1041_ASM.Models;

public interface ICartService
{
    Cart GetOrCreateCart(int userId);
    void AddToCart(int userId, int foodItemId, int quantity);
    void AddComboToCart(int userId, int comboId, int quantity);
    Cart GetByUserID(int userId);
    void RemoveCartItem(int cartItemId);
    void UpdateCartItemQuantity(int cartItemId, int quantity);
    decimal CalculateCartTotal(int userId);
    int GetCartItemCount(int userId);
    void ClearCart(int userId);
}