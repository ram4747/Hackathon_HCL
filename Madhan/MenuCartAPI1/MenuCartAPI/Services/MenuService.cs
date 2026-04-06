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