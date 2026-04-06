namespace RetailOrderingAPI.Models
{
    public class Promotion
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Type { get; set; } // Coupon / Loyalty / Seasonal

        public string? Code { get; set; }

        public decimal DiscountValue { get; set; }

        public int Points { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}