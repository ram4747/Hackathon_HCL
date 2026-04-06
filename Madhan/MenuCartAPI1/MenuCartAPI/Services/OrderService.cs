public class OrderService
{
    private readonly AppDbContext _context;
    private readonly CartService _cart;

    public OrderService(AppDbContext context, CartService cart)
    {
        _context = context;
        _cart = cart;
    }

    public string PlaceOrder(int userId)
    {
        var cartItems = _cart.GetCart();

        if (!cartItems.Any())
            return "Cart is empty";

        decimal total = 0;

        foreach (var item in cartItems)
        {
            var menu = _context.MenuItems.Find(item.ItemId);
            if (menu != null)
                total += menu.Price * item.Quantity;
        }

        var order = new Order
        {
            UserId = userId,
            TotalAmount = total,
            Status = "Pending",
            Items = cartItems.Select(c => new OrderItem
            {
                ItemId = c.ItemId,
                Quantity = c.Quantity
            }).ToList()
        };

        _context.Orders.Add(order);
        _context.SaveChanges();
        _cart.ClearCart();

        return "Order Placed Successfully";
    }
}