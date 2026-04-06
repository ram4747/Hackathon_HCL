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

        public OrderService(AppDbContext context)
        {
            _context = context;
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