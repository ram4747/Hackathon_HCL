using Backend_HCL.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend_HCL.Controllers
{
    [ApiController]
    [Route("api/menu")]
    public class MenuController : ControllerBase
    {
        private readonly MenuService _service;

        public MenuController(MenuService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetMenu()
        {
            return Ok(_service.GetMenu());
        }
    }
}
