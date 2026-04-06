using Backend_HCL.Models;
using Backend_HCL.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend_HCL.Controllers
{
    [ApiController]
    [Route("api/cart")]
    public class CartController : ControllerBase
    {
        private readonly CartService _service;

        public CartController(CartService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetCart()
        {
            return Ok(_service.GetCart());
        }

        [HttpPost("add")]
        public IActionResult Add(CartItem item)
        {
            return Ok(new { message = _service.AddToCart(item) });
        }

        [HttpDelete("remove/{itemId}")]
        public IActionResult Remove(int itemId)
        {
            return Ok(new { message = _service.RemoveFromCart(itemId) });
        }
    }
}
