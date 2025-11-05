using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.DTO;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly AppDbContext _db;

    public CustomersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("birthdays")]
    public async Task<IActionResult> GetBirthdays([FromQuery] DateTime date)
    {
        var month = date.Month;
        var day = date.Day;

        var list = await _db.Customers
            .Where(c => c.BirthDate.HasValue && c.BirthDate.Value.Month == month && c.BirthDate.Value.Day == day)
            .Select(c => new CustomerDto { Id = c.Id, FullName = c.FullName, BirthDate = c.BirthDate })
            .ToListAsync();

        return Ok(list);
    }
}