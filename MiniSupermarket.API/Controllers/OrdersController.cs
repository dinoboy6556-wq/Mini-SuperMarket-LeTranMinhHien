using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.ComponentModel.DataAnnotations;
using System.Data;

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
                o.Id, o.CreatedAtUtc, o.CashierUsername, o.Total, o.RewardPointsAwarded,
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
            o.Id, o.CreatedAtUtc, o.CashierUsername, o.Total, o.RewardPointsAwarded,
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
    [HttpPost("/api/checkout")]
    public async Task<IActionResult> Checkout(CheckoutRequest request, CancellationToken cancellationToken)
    {
        if (request.Items is null || request.Items.Count == 0 || request.Items.Count > 100 || request.Items.Any(i => i is null || i.Quantity <= 0 || i.Quantity > 100000))
            return BadRequest(new { message = "Giỏ hàng không hợp lệ." });
        if (request.Items.GroupBy(i => i.ProductId).Any(g => g.Select(i => i.UnitPrice).Distinct().Count() != 1))
            return BadRequest(new { message = "Giá sản phẩm trong giỏ không nhất quán." });
        var items = request.Items.GroupBy(i => i.ProductId).Select(g => new { Id = g.Key, Quantity = g.Sum(i => (long)i.Quantity), Price = g.First().UnitPrice }).ToList();
        if (items.Any(i => i.Quantity > 100000)) return BadRequest(new { message = "Số lượng quá lớn." });
        Customer? customer = null;
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
            {
                customer = await db.Customers.SingleOrDefaultAsync(c => c.PhoneNumber == request.CustomerPhone.Trim(), cancellationToken);
                if (customer is null) return BadRequest(new { message = "Không tìm thấy khách hàng." });
            }

            var productIds = items.Select(item => item.Id).ToArray();
            var products = await db.Products.AsNoTracking().Where(product => productIds.Contains(product.ProductId))
                .ToDictionaryAsync(product => product.ProductId, cancellationToken);
            if (products.Count != items.Count)
                return NotFound(new { message = "Không tìm thấy một hoặc nhiều sản phẩm trong giỏ." });

            decimal orderTotal = 0;
            foreach (var item in items)
            {
                var product = products[item.Id];
                if (product.Price != item.Price)
                    return Conflict(new { message = $"Giá {product.ProductName} đã thay đổi. Hãy tải lại và chọn lại sản phẩm." });
                orderTotal += product.Price * item.Quantity;
                if (orderTotal > 9999999999999999.99m)
                    return BadRequest(new { message = "Tổng tiền vượt giới hạn." });
            }
            if (request.CashReceived < orderTotal)
                return BadRequest(new { message = "Tiền khách đưa chưa đủ." });

            foreach (var item in items.OrderBy(item => item.Id))
            {
                var product = products[item.Id];
                int quantity = (int)item.Quantity;
                int changed = await db.Products
                    .Where(p => p.ProductId == item.Id && p.StockQuantity >= quantity && p.Price == product.Price)
                    .ExecuteUpdateAsync(setters => setters.SetProperty(p => p.StockQuantity, p => p.StockQuantity - quantity), cancellationToken);
                if (changed != 1)
                    return Conflict(new { message = $"{product.ProductName} không đủ tồn kho hoặc đã đổi giá." });
            }

            int rewardPoints = customer is null ? 0 :
                (int)Math.Min(Math.Min(decimal.Floor(orderTotal / 10000m), 1_000_000m),
                    Math.Max(0, 1_000_000 - customer.RewardPoints));
            var order = new SaleOrder
            {
                CreatedAtUtc = DateTime.UtcNow,
                CashierUsername = User.Identity!.Name!,
                CustomerId = customer?.CustomerId,
                Total = orderTotal,
                RewardPointsAwarded = rewardPoints,
                Details = items.Select(item =>
                {
                    var product = products[item.Id];
                    return new OrderDetail
                    {
                        ProductId = product.ProductId, ProductName = product.ProductName,
                        UnitPrice = product.Price, Quantity = (int)item.Quantity
                    };
                }).ToList()
            };
            db.Orders.Add(order);
            if (customer is not null) customer.RewardPoints += rewardPoints;
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Ok(new { order.Id, order.Total, order.RewardPointsAwarded, change = request.CashReceived - order.Total });
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            await transaction.RollbackAsync(CancellationToken.None);
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "Thanh toán thất bại. Giao dịch đã được hoàn tác." });
        }
    }

    [HttpDelete("{id:int}")]
    [HttpDelete("cancel/{id:int}")]
    [HttpDelete("/api/checkout/cancel/{id:int}")]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var order = await db.Orders.Include(item => item.Details)
                .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
            if (order is null) return NotFound(new { message = "Không tìm thấy hóa đơn cần hủy." });
            if (!User.IsInRole("Admin") &&
                !string.Equals(order.CashierUsername, User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
                return Forbid();

            if (order.InventoryWasDeducted)
            {
                foreach (var item in order.Details.GroupBy(detail => detail.ProductId)
                             .Select(group => new { ProductId = group.Key, Quantity = group.Sum(detail => (long)detail.Quantity) })
                             .OrderBy(item => item.ProductId))
                {
                    if (item.Quantity > int.MaxValue)
                        return Conflict(new { message = "Số lượng hoàn kho vượt giới hạn." });
                    int quantity = (int)item.Quantity;
                    int restored = await db.Products.Where(product => product.ProductId == item.ProductId &&
                            product.StockQuantity <= int.MaxValue - quantity)
                        .ExecuteUpdateAsync(setters => setters.SetProperty(product => product.StockQuantity,
                            product => product.StockQuantity + quantity), cancellationToken);
                    if (restored != 1)
                        return Conflict(new { message = "Không thể hoàn tồn kho cho một sản phẩm trong hóa đơn." });
                }
            }

            if (order.CustomerId is int customerId && order.RewardPointsAwarded > 0)
            {
                var customer = await db.Customers.SingleOrDefaultAsync(item => item.CustomerId == customerId, cancellationToken);
                if (customer is null || customer.RewardPoints < order.RewardPointsAwarded)
                    return Conflict(new { message = "Điểm thưởng hiện tại không đủ để hoàn tác hóa đơn." });
                customer.RewardPoints -= order.RewardPointsAwarded;
            }

            db.Orders.Remove(order);
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Ok(new { message = $"Đã hủy hóa đơn #{id}, hoàn tồn kho và điều chỉnh điểm thưởng." });
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            await transaction.RollbackAsync(CancellationToken.None);
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "Hủy hóa đơn thất bại. Giao dịch đã được hoàn tác." });
        }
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
