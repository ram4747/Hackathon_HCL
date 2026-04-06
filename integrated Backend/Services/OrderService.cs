using Microsoft.EntityFrameworkCore;
using Backend_HCL.Data;
using Backend_HCL.DTOs;
using Backend_HCL.Models;
using System.Collections.Generic;
using System.Linq;

namespace Backend_HCL.Services
{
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
                CreatedAt = DateTime.Now,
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

        public List<OrderResponseDto> GetMyOrders(int userId)
        {
            return _context.Orders
                .Include(o => o.Items)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => MapToDto(o))
                .ToList();
        }

        public OrderResponseDto GetOrderById(int orderId)
        {
            var order = _context.Orders
                .Include(o => o.Items)
                .FirstOrDefault(o => o.OrderId == orderId);

            if (order == null) return null;
            return MapToDto(order);
        }

        public object GetOrderStatus(int orderId)
        {
            return _context.Orders
                .Where(o => o.OrderId == orderId)
                .Select(o => new { o.OrderId, o.Status, o.CreatedAt })
                .FirstOrDefault();
        }

        public string UpdateStatus(int orderId, string status)
        {
            var allowed = new[] { "Pending", "Preparing", "Delivered" };
            if (!allowed.Contains(status))
                return "Invalid status. Allowed: Pending, Preparing, Delivered";

            var order = _context.Orders.Find(orderId);
            if (order == null) return "Order not found";

            order.Status = status;
            _context.SaveChanges();
            return "Status Updated";
        }

        public List<OrderResponseDto> GetAllOrders()
        {
            return _context.Orders
                .Include(o => o.Items)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => MapToDto(o))
                .ToList();
        }

        private static OrderResponseDto MapToDto(Order o)
        {
            return new OrderResponseDto
            {
                OrderId = o.OrderId,
                UserId = o.UserId,
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                CreatedAt = o.CreatedAt,
                Items = o.Items?.Select(i => new OrderItemDto
                {
                    OrderItemId = i.OrderItemId,
                    ItemId = i.ItemId,
                    Quantity = i.Quantity
                }).ToList()
            };
        }
    }
}