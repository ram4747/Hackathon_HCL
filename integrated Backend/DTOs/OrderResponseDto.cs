using System;
using System.Collections.Generic;

namespace Backend_HCL.DTOs
{
    public class OrderResponseDto
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<OrderItemDto> Items { get; set; }
    }

    public class OrderItemDto
    {
        public int OrderItemId { get; set; }
        public int ItemId { get; set; }
        public int Quantity { get; set; }
    }

    public class UpdateStatusDto
    {
        public int OrderId { get; set; }
        public string Status { get; set; }
    }
}