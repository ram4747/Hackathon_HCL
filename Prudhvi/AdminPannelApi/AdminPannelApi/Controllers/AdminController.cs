using Microsoft.AspNetCore.Mvc;
using RetailOrderingAPI.Models;
using RetailOrderingAPI.Services;

namespace RetailOrderingAPI.Controllers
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

        // ADD MENU
        [HttpPost("menu")]
        public async Task<IActionResult> AddMenu(MenuItem item)
        {
            return Ok(await _service.AddMenu(item));
        }

        // UPDATE MENU
        [HttpPut("menu/update/{id}")]
        public async Task<IActionResult> UpdateMenu(int id, MenuItem item)
        {
            var result = await _service.UpdateMenu(id, item);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // DELETE MENU
        [HttpDelete("menu/delete/{id}")]
        public async Task<IActionResult> DeleteMenu(int id)
        {
            var result = await _service.DeleteMenu(id);

            if (!result)
                return NotFound();

            return Ok("Menu deleted successfully");
        }
        // GET ALL MENU ITEMS
        [HttpGet("menu")]
        public async Task<IActionResult> GetMenu()
        {
            return Ok(await _service.GetMenu());
        }

        // GET ALL ORDERS (ADMIN ONLY VIEW)
        [HttpGet("orders")]
        public async Task<IActionResult> GetOrders()
        {
            return Ok(await _service.GetOrders());
        }

        // ADD PROMOTION
        [HttpPost("promotion")]
        public async Task<IActionResult> AddPromotion(Promotion promotion)
        {
            return Ok(await _service.AddPromotion(promotion));
        }

        // GET PROMOTIONS
        [HttpGet("promotions")]
        public async Task<IActionResult> GetPromotions()
        {
            return Ok(await _service.GetPromotions());
        }

        // UPDATE PROMOTION
        [HttpPut("promotion/update/{id}")]
        public async Task<IActionResult> UpdatePromotion(int id, Promotion promotion)
        {
            var result = await _service.UpdatePromotion(id, promotion);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // DELETE PROMOTION
        [HttpDelete("promotion/delete/{id}")]
        public async Task<IActionResult> DeletePromotion(int id)
        {
            var result = await _service.DeletePromotion(id);

            if (!result)
                return NotFound();

            return Ok("Promotion deleted successfully");
        }
    }
}