using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/order")]
public class OrderController : ControllerBase
{
    private readonly OrderService _service;

    public OrderController(OrderService service)
    {
        _service = service;
    }

    [HttpPost("place")]
    public IActionResult PlaceOrder(int userId)
    {
        return Ok(new { message = _service.PlaceOrder(userId) });
    }
}