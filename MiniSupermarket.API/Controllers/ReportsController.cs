using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers;

[ApiController, Route("api/reports"), Authorize(Roles = "Admin")]
public class ReportsController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet("daily")]
    public async Task<IActionResult> Daily([FromQuery] DateOnly date)
    {
        var start = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified).AddHours(-7);
        var end = start.AddDays(1);
        var orders = db.Orders.AsNoTracking().Where(o => o.CreatedAtUtc >= start && o.CreatedAtUtc < end);
        var totalOrders = await orders.CountAsync();
        var revenue = await orders.SumAsync(o => (decimal?)o.Total) ?? 0;
        var best = await db.OrderDetails.AsNoTracking().Where(d => d.SaleOrder!.CreatedAtUtc >= start && d.SaleOrder.CreatedAtUtc < end)
            .GroupBy(d => new { d.ProductId, d.ProductName })
            .Select(g => new { g.Key.ProductName, Quantity = g.Sum(d => d.Quantity) })
            .OrderByDescending(x => x.Quantity).ThenBy(x => x.ProductName).FirstOrDefaultAsync();
        return Ok(new { totalOrders, totalRevenue = revenue, bestSeller = best?.ProductName, bestQuantity = best?.Quantity ?? 0 });
    }
}
