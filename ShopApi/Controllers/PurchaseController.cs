using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.DTO;

[ApiController]
[Route("api/[controller]")]
public class PurchaseController : ControllerBase
{
    private readonly AppDbContext _db;

    public PurchaseController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("recent")]
    public async Task<IActionResult> GetRecentPurchases([FromQuery] int days = 30)
    {
        var from = DateTime.UtcNow.AddDays(-days);

        var q = await _db.Orders
            .Where(o => o.Date >= from)
            .GroupBy(o => o.CustomerId)
            .Select(g => new { CustomerId = g.Key, LastDate = g.Max(o => o.Date) })
            .ToListAsync();

        var customerIds = q.Select(x => x.CustomerId).ToList();

        var customers = await _db.Customers
            .Where(c => customerIds.Contains(c.Id))
            .ToListAsync();

        var result = from item in q
            join c in customers on item.CustomerId equals c.Id
            select new PurchaseDto { CustomerId = c.Id, FullName = c.FullName, LastPurchaseDate = item.LastDate };

        return Ok(result);
    }
}