using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate(); 

    if (!db.Customers.Any())
    {
        var p1 = new Product { Name = "Bread", Category = "Food", Article = "BRD-001", Price = 1.5m };
        var p2 = new Product { Name = "Milk", Category = "Food", Article = "MLK-001", Price = 0.9m };
        var p3 = new Product { Name = "Soap", Category = "Household", Article = "SOP-01", Price = 2.5m };

        db.Products.AddRange(p1, p2, p3);
        db.SaveChanges();

        var c1 = new Customer { FullName = "John Ronk", BirthDate = new DateTime(2003, 2, 3) };
        var c2 = new Customer { FullName = "Kirito Asuna", BirthDate = new DateTime(1900, 11, 5) };
        db.Customers.AddRange(c1, c2);
        db.SaveChanges();

        var o1 = new Order { CustomerId = c1.Id, Date = DateTime.UtcNow.AddDays(-2) };
        var oi1 = new OrderItem { Order = o1, ProductId = p1.Id, Quantity = 2, Price = p1.Price };
        var oi2 = new OrderItem { Order = o1, ProductId = p2.Id, Quantity = 1, Price = p2.Price };
        o1.Items.Add(oi1);
        o1.Items.Add(oi2);
        o1.TotalPrice = oi1.Quantity * oi1.Price + oi2.Quantity * oi2.Price;

        var o2 = new Order { CustomerId = c2.Id, Date = DateTime.UtcNow.AddDays(-10) };
        var oi3 = new OrderItem { Order = o2, ProductId = p3.Id, Quantity = 3, Price = p3.Price };
        o2.Items.Add(oi3);
        o2.TotalPrice = oi3.Quantity * oi3.Price;

        db.Orders.AddRange(o1, o2);
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
