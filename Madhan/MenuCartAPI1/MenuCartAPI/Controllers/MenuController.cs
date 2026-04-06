using Microsoft.AspNetCore.Mvc;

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