using Microsoft.AspNetCore.Mvc;
using Backend_HCL.DTOs;
using Backend_HCL.Services;

namespace Backend_HCL.Controllers
{
    [ApiController]
    [Route("api/order")]
    public class OrderController : ControllerBase
    {
        private readonly OrderService _service;

        public OrderController(OrderService service)
        {
            _service = service;
        }

        // GET MY ORDERS - hardcode userId = 1 for testing
        [HttpGet("my")]
        public IActionResult MyOrders()
        {
            int userId = 1; // ⚠️ hardcoded for testing - remove when Auth is ready
            return Ok(_service.GetMyOrders(userId));
        }

        // GET ORDER BY ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var order = _service.GetOrderById(id);
            if (order == null)
                return NotFound(new { message = "Order not found" });

            return Ok(order);
        }

        // GET STATUS ONLY (Polling)
        [HttpGet("{id}/status")]
        public IActionResult GetStatus(int id)
        {
            var status = _service.GetOrderStatus(id);
            if (status == null)
                return NotFound(new { message = "Order not found" });

            return Ok(status);
        }

        // UPDATE STATUS
        [HttpPut("status")]
        public IActionResult UpdateStatus([FromBody] UpdateStatusDto dto)
        {
            if (dto == null || dto.OrderId == 0 || string.IsNullOrWhiteSpace(dto.Status))
                return BadRequest(new { message = "OrderId and Status are required" });

            var result = _service.UpdateStatus(dto.OrderId, dto.Status);

            if (result == "Order not found") return NotFound(new { message = result });
            if (result.StartsWith("Invalid")) return BadRequest(new { message = result });

            return Ok(new { message = result });
        }

        // GET ALL ORDERS
        [HttpGet("all")]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAllOrders());
        }

        // PLACE ORDER
        [HttpPost("place")]
        public IActionResult PlaceOrder(int userId)
        {
            return Ok(new { message = _service.PlaceOrder(userId) });
        }
    }
}