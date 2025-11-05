using System.ComponentModel.DataAnnotations;

namespace ShopApi.Models;

public class Customer
{
    public int Id { get; set; }

    [Required] public string FullName { get; set; } = string.Empty;

    public DateTime? BirthDate { get; set; }

    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    public List<Order> Orders { get; set; } = new();
}