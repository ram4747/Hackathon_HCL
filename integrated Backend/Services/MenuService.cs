using Backend_HCL.Data;
using Backend_HCL.Models;

namespace Backend_HCL.Services
{
    public class MenuService
    {
        private readonly AppDbContext _context;

        public MenuService(AppDbContext context)
        {
            _context = context;
        }

        public List<MenuItem> GetMenu()
        {
            return _context.MenuItems.ToList();
        }
    }
}
