namespace ShopApi.Models;

public class Order
{
    public int Id { get; set; }

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public DateTime Date { get; set; } = DateTime.UtcNow;

    public decimal TotalPrice { get; set; }

    public List<OrderItem> Items { get; set; } = new();
}