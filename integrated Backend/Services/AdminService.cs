using Microsoft.EntityFrameworkCore;
using Backend_HCL.Data;
using Backend_HCL.Models;

namespace Backend_HCL.Services
{
    public class AdminService : IAdminService
    {
        private readonly AppDbContext _context;

        public AdminService(AppDbContext context)
        {
            _context = context;
        }

        // ADD MENU
        public async Task<MenuItem> AddMenu(MenuItem item)
        {
            _context.MenuItems.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        // UPDATE MENU
        public async Task<MenuItem> UpdateMenu(int id, MenuItem item)
        {
            var menu = await _context.MenuItems.FindAsync(id);
            if (menu == null) return null;

            menu.Name = item.Name;
            menu.Price = item.Price;
            menu.Category = item.Category;
            menu.Description = item.Description;
            menu.IsAvailable = item.IsAvailable;

            await _context.SaveChangesAsync();
            return menu;
        }

        // DELETE MENU
        public async Task<bool> DeleteMenu(int id)
        {
            var menu = await _context.MenuItems.FindAsync(id);
            if (menu == null) return false;

            _context.MenuItems.Remove(menu);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<MenuItem>> GetMenu()
        {
            return await _context.MenuItems.ToListAsync();
        }

        // GET ALL ORDERS (ADMIN VIEW)
        public async Task<List<Order>> GetOrders()
        {
            return await _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.MenuItem)
                .ToListAsync();
        }

        public async Task<Promotion> AddPromotion(Promotion promotion)
        {
            _context.Promotions.Add(promotion);
            await _context.SaveChangesAsync();
            return promotion;
        }

        public async Task<List<Promotion>> GetPromotions()
        {
            return await _context.Promotions.ToListAsync();
        }

        public async Task<Promotion> UpdatePromotion(int id, Promotion promotion)
        {
            var promo = await _context.Promotions.FindAsync(id);
            if (promo == null) return null;

            promo.Title = promotion.Title;
            promo.Type = promotion.Type;
            promo.Code = promotion.Code;
            promo.DiscountValue = promotion.DiscountValue;
            promo.Points = promotion.Points;
            promo.StartDate = promotion.StartDate;
            promo.EndDate = promotion.EndDate;
            promo.IsActive = promotion.IsActive;

            await _context.SaveChangesAsync();
            return promo;
        }

        public async Task<bool> DeletePromotion(int id)
        {
            var promo = await _context.Promotions.FindAsync(id);
            if (promo == null) return false;

            _context.Promotions.Remove(promo);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
