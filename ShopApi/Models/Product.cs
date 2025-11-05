using System.ComponentModel.DataAnnotations;

namespace ShopApi.Models;


public class Product
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string? Category { get; set; }

    public string? Article { get; set; }

    public decimal Price { get; set; }

    public List<OrderItem> OrderItems { get; set; } = new();
}