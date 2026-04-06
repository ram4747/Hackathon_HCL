using Microsoft.AspNetCore.Mvc;
using Backend_HCL.Models;
using Backend_HCL.Services;

namespace Backend_HCL.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _service;

        public AdminController(IAdminService service)
        {
            _service = service;
        }

        [HttpPost("menu")]
        public async Task<IActionResult> AddMenu(MenuItem item)
        {
            return Ok(await _service.AddMenu(item));
        }

        [HttpPut("menu/update/{id}")]
        public async Task<IActionResult> UpdateMenu(int id, MenuItem item)
        {
            var result = await _service.UpdateMenu(id, item);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("menu/delete/{id}")]
        public async Task<IActionResult> DeleteMenu(int id)
        {
            var result = await _service.DeleteMenu(id);
            if (!result) return NotFound();
            return Ok("Menu deleted successfully");
        }

        [HttpGet("menu")]
        public async Task<IActionResult> GetMenu()
        {
            return Ok(await _service.GetMenu());
        }

        [HttpGet("orders")]
        public async Task<IActionResult> GetOrders()
        {
            return Ok(await _service.GetOrders());
        }

        [HttpPost("promotion")]
        public async Task<IActionResult> AddPromotion(Promotion promotion)
        {
            return Ok(await _service.AddPromotion(promotion));
        }

        [HttpGet("promotions")]
        public async Task<IActionResult> GetPromotions()
        {
            return Ok(await _service.GetPromotions());
        }

        [HttpPut("promotion/update/{id}")]
        public async Task<IActionResult> UpdatePromotion(int id, Promotion promotion)
        {
            var result = await _service.UpdatePromotion(id, promotion);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("promotion/delete/{id}")]
        public async Task<IActionResult> DeletePromotion(int id)
        {
            var result = await _service.DeletePromotion(id);
            if (!result) return NotFound();
            return Ok("Promotion deleted successfully");
        }
    }
}
