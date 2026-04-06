using Backend_HCL.Models;

namespace Backend_HCL.Services
{
    public class CartService
    {
        private static List<CartItem> cart = new List<CartItem>();

        public List<CartItem> GetCart()
        {
            return cart;
        }

        public string AddToCart(CartItem item)
        {
            var existing = cart.FirstOrDefault(c => c.ItemId == item.ItemId);
            if (existing != null)
                existing.Quantity += item.Quantity;
            else
                cart.Add(item);
            return "Added to cart";
        }

        public string RemoveFromCart(int itemId)
        {
            var item = cart.FirstOrDefault(c => c.ItemId == itemId);
            if (item == null) return "Item not found";
            cart.Remove(item);
            return "Removed from cart";
        }

        public void ClearCart()
        {
            cart.Clear();
        }
    }
}
