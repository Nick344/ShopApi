namespace ShopApi.DTO;

public class PurchaseDto
{
    public int CustomerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateTime LastPurchaseDate { get; set; }
}