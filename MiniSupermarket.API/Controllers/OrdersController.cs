using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Controllers;

[ApiController, Route("api/orders"), Authorize(Roles = "Admin,Cashier")]
public class OrdersController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken cancellationToken = default)
    {
        if (page < 1 || page > 100000 || pageSize < 1 || pageSize > 100)
            return BadRequest(new { message = "Tham số phân trang không hợp lệ." });
        var query = db.Orders.AsNoTracking();
        int total = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(o => o.CreatedAtUtc).ThenByDescending(o => o.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(o => new
            {
                o.Id, o.CreatedAtUtc, o.CashierUsername, o.Total,
                CustomerName = db.Customers.Where(c => c.CustomerId == o.CustomerId).Select(c => c.CustomerName).FirstOrDefault(),
                ItemCount = o.Details.Sum(d => d.Quantity)
            }).ToListAsync(cancellationToken);
        return Ok(new { total, page, pageSize, items });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Detail(int id, CancellationToken cancellationToken)
    {
        var order = await db.Orders.AsNoTracking().Where(o => o.Id == id).Select(o => new
        {
            o.Id, o.CreatedAtUtc, o.CashierUsername, o.Total,
            CustomerName = db.Customers.Where(c => c.CustomerId == o.CustomerId).Select(c => c.CustomerName).FirstOrDefault(),
            Details = o.Details.OrderBy(d => d.Id).Select(d => new
            {
                d.ProductId, d.ProductName, d.UnitPrice, d.Quantity, LineTotal = d.UnitPrice * d.Quantity
            }).ToList()
        }).FirstOrDefaultAsync(cancellationToken);
        return order is null ? NotFound(new { message = "Không tìm thấy hóa đơn." }) : Ok(order);
    }

    [HttpGet("catalog")]
    public async Task<IActionResult> Catalog([FromQuery] string? keyword)
    {
        var query = db.Products.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(p => p.Barcode.Contains(keyword) || p.ProductName.Contains(keyword));
        return Ok(await query.OrderBy(p => p.ProductName).Select(p => new { p.ProductId, p.Barcode, p.ProductName, p.Price, p.StockQuantity }).ToListAsync());
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(CheckoutRequest request, CancellationToken cancellationToken)
    {
        if (request.Items.Count == 0 || request.Items.Count > 100 || request.Items.Any(i => i.Quantity <= 0 || i.Quantity > 100000))
            return BadRequest(new { message = "Giỏ hàng không hợp lệ." });
        if (request.Items.GroupBy(i => i.ProductId).Any(g => g.Select(i => i.UnitPrice).Distinct().Count() != 1))
            return BadRequest(new { message = "Giá sản phẩm trong giỏ không nhất quán." });
        var items = request.Items.GroupBy(i => i.ProductId).Select(g => new { Id = g.Key, Quantity = g.Sum(i => (long)i.Quantity), Price = g.First().UnitPrice }).ToList();
        if (items.Any(i => i.Quantity > 100000)) return BadRequest(new { message = "Số lượng quá lớn." });
        int? customerId = null;
        if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
        {
            customerId = await db.Customers.Where(c => c.PhoneNumber == request.CustomerPhone.Trim()).Select(c => (int?)c.CustomerId).SingleOrDefaultAsync(cancellationToken);
            if (customerId is null) return BadRequest(new { message = "Không tìm thấy khách hàng." });
        }
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var order = new SaleOrder { CreatedAtUtc = DateTime.UtcNow, CashierUsername = User.Identity!.Name!, CustomerId = customerId };
        foreach (var item in items.OrderBy(i => i.Id))
        {
            var product = await db.Products.AsNoTracking().SingleOrDefaultAsync(p => p.ProductId == item.Id, cancellationToken);
            if (product is null) return NotFound(new { message = "Không tìm thấy sản phẩm." });
            if (product.Price != item.Price) return Conflict(new { message = $"Giá {product.ProductName} đã thay đổi. Hãy tải lại và chọn lại sản phẩm." });
            int quantity = (int)item.Quantity;
            int changed = await db.Products.Where(p => p.ProductId == item.Id && p.StockQuantity >= quantity && p.Price == product.Price)
                .ExecuteUpdateAsync(setters => setters.SetProperty(p => p.StockQuantity, p => p.StockQuantity - quantity), cancellationToken);
            if (changed != 1) return Conflict(new { message = $"{product.ProductName} không đủ tồn kho hoặc đã đổi giá." });
            order.Details.Add(new OrderDetail { ProductId = product.ProductId, ProductName = product.ProductName, UnitPrice = product.Price, Quantity = quantity });
            order.Total += product.Price * quantity;
            if (order.Total > 9999999999999999.99m) return BadRequest(new { message = "Tổng tiền vượt giới hạn." });
        }
        if (request.CashReceived < order.Total) return BadRequest(new { message = "Tiền khách đưa chưa đủ." });
        db.Orders.Add(order);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Ok(new { order.Id, order.Total, change = request.CashReceived - order.Total });
    }
}

public class CheckoutRequest
{
    public string? CustomerPhone { get; set; }
    public List<CheckoutItem> Items { get; set; } = new();
    [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)] public decimal CashReceived { get; set; }
}

public class CheckoutItem
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
