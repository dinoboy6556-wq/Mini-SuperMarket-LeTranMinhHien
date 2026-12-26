using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers;

[ApiController, Route("api/reports"), Authorize(Roles = "Admin")]
public sealed class ReportsController(SupermarketDbContext db, IConfiguration configuration) : ControllerBase
{
    private string ConnectionString => configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Chưa cấu hình ConnectionStrings:DefaultConnection.");

    [HttpGet("daily")]
    public async Task<IActionResult> Daily([FromQuery] DateOnly date, CancellationToken cancellationToken)
    {
        DateTime from = DateTime.SpecifyKind(date.ToDateTime(TimeOnly.MinValue).AddHours(-7), DateTimeKind.Utc);
        DateTime to = from.AddDays(1);
        var orders = db.Orders.AsNoTracking().Where(order => order.CreatedAtUtc >= from && order.CreatedAtUtc < to);
        var totalOrders = await orders.CountAsync(cancellationToken);
        var revenue = await orders.SumAsync(order => (decimal?)order.Total, cancellationToken) ?? 0;
        var best = await db.OrderDetails.AsNoTracking()
            .Where(detail => detail.SaleOrder!.CreatedAtUtc >= from && detail.SaleOrder.CreatedAtUtc < to)
            .GroupBy(detail => new { detail.ProductId, detail.ProductName })
            .Select(group => new { group.Key.ProductName, Quantity = group.Sum(detail => detail.Quantity) })
            .OrderByDescending(item => item.Quantity).ThenBy(item => item.ProductName)
            .FirstOrDefaultAsync(cancellationToken);
        return Ok(new { totalOrders, totalRevenue = revenue, bestSeller = best?.ProductName, bestQuantity = best?.Quantity ?? 0 });
    }

    [HttpGet("revenue-by-cashier")]
    public async Task<ActionResult<IReadOnlyList<CashierRevenueDto>>> RevenueByCashier(CancellationToken cancellationToken)
    {
        const string procedure = "dbo.sp_GetRevenueByCashier";
        var rows = new List<CashierRevenueDto>();
        await using var connection = new SqlConnection(ConnectionString);
        await using var command = new SqlCommand(procedure, connection) { CommandType = CommandType.StoredProcedure };
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            rows.Add(new CashierRevenueDto(reader.GetString(0), reader.GetInt32(1), reader.GetDecimal(2), reader.GetInt32(3)));
        return Ok(rows);
    }

    [HttpGet("revenue-by-date-range")]
    public async Task<ActionResult<DateRangeRevenueDto>> RevenueByDateRange(
        [FromQuery] DateOnly fromDate, [FromQuery] DateOnly toDate, CancellationToken cancellationToken)
    {
        if (toDate < fromDate)
            return BadRequest(new { message = "toDate phải cùng hoặc sau fromDate." });

        DateTime from = DateTime.SpecifyKind(fromDate.ToDateTime(TimeOnly.MinValue).AddHours(-7), DateTimeKind.Utc);
        DateTime to = DateTime.SpecifyKind(toDate.AddDays(1).ToDateTime(TimeOnly.MinValue).AddHours(-7), DateTimeKind.Utc);
        await using var connection = new SqlConnection(ConnectionString);
        await using var command = new SqlCommand("dbo.sp_GetRevenueByDateRange", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@FromDate", SqlDbType.DateTime2).Value = from;
        command.Parameters.Add("@ToDate", SqlDbType.DateTime2).Value = to;
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            return Ok(new DateRangeRevenueDto(0, 0, 0, fromDate, toDate));
        return Ok(new DateRangeRevenueDto(reader.GetInt32(0), reader.GetDecimal(1), reader.GetInt32(2), fromDate, toDate));
    }

    [HttpGet("top-products")]
    public async Task<ActionResult<IReadOnlyList<TopSellingProductDto>>> TopProducts(CancellationToken cancellationToken)
    {
        var rows = new List<TopSellingProductDto>();
        await using var connection = new SqlConnection(ConnectionString);
        await using var command = new SqlCommand("dbo.sp_GetTop5SellingProducts", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            rows.Add(new TopSellingProductDto(reader.GetInt32(0), reader.GetString(1), reader.GetInt32(2), reader.GetDecimal(3)));
        return Ok(rows);
    }
}

public sealed record CashierRevenueDto(string CashierUsername, int TotalOrders, decimal TotalRevenue, int TotalPointsAwarded);
public sealed record DateRangeRevenueDto(int TotalOrders, decimal TotalRevenue, int TotalPointsAwarded, DateOnly FromDate, DateOnly ToDate);
public sealed record TopSellingProductDto(int ProductId, string ProductName, int QuantitySold, decimal Revenue);
