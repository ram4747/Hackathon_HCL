using System.ComponentModel.DataAnnotations;

namespace Backend_HCL.Models
{
    public class MenuItem
    {
        [Key]
        public int ItemId { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsAvailable { get; set; } = true;
        [Required]
        public decimal Price { get; set; }
    }
}
