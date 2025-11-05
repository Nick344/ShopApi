using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.DTO;

[ApiController]
[Route("api/[controller]")]
public class CategoryControllers : ControllerBase
{
    private readonly AppDbContext _db;

    public CategoryControllers(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("customer/{customerId}")]
    public async Task<IActionResult> GetCategoriesForCustomer(int customerId)
    {
        var q = await _db.Orders
            .Where(o => o.CustomerId == customerId)
            .SelectMany(o => o.Items)
            .Include(i => i.Product)
            .Where(i => i.Product != null)
            .GroupBy(i => i.Product!.Category)
            .Select(g => new CategoryStatDto { Category = g.Key, Quantity = g.Sum(i => i.Quantity) })
            .ToListAsync();

        return Ok(q);
    }
}