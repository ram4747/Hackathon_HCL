using System.ComponentModel.DataAnnotations;

public class MenuItem
{
    [Key]
    public int ItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
}