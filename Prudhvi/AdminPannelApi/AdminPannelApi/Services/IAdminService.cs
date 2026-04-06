using RetailOrderingAPI.Models;

namespace RetailOrderingAPI.Services
{
    public interface IAdminService
    {
        Task<MenuItem> AddMenu(MenuItem item);
        Task<MenuItem> UpdateMenu(int id, MenuItem item);
        Task<bool> DeleteMenu(int id);
        Task<List<MenuItem>> GetMenu();

        Task<List<Order>> GetOrders();

        Task<Promotion> AddPromotion(Promotion promotion);
        Task<List<Promotion>> GetPromotions();
        Task<Promotion> UpdatePromotion(int id, Promotion promotion);
        Task<bool> DeletePromotion(int id);
    }
}