using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/ado-products")]
[Authorize(Roles = "Admin,Cashier,Warehouse")]
public sealed class AdoProductController(IConfiguration configuration) : ControllerBase
{
    private string ConnectionString => configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Chưa cấu hình ConnectionStrings:DefaultConnection.");

    [HttpGet("barcode/{barcode}")]
    [ProducesResponseType<ProductLookupDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductLookupDto>> GetByBarcode(string barcode, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(barcode))
            return BadRequest(new { message = "Mã vạch không được để trống." });

        const string sql = """
            SELECT ProductId, Barcode, ProductName, Price, StockQuantity
            FROM Products
            WHERE Barcode = @Barcode;
            """;

        await using var connection = new SqlConnection(ConnectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Barcode", SqlDbType.NVarChar, 50).Value = barcode.Trim();
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch: {barcode.Trim()}" });

        return Ok(ReadProduct(reader));
    }

    [HttpGet("disconnected-cache")]
    public ActionResult<DisconnectedProductsResponse> GetDisconnectedCache()
    {
        const string sql = """
            SELECT ProductId, Barcode, ProductName, Price, StockQuantity
            FROM Products
            ORDER BY ProductId;
            """;
        var table = new DataTable("CachedProducts");
        using (var connection = new SqlConnection(ConnectionString))
        using (var command = new SqlCommand(sql, connection))
        using (var adapter = new SqlDataAdapter(command))
            adapter.Fill(table);

        // Fill đã tự mở rồi đóng kết nối. Việc chuyển DataRow thành DTO diễn ra độc lập với SQL.
        var products = table.AsEnumerable().Select(row => new ProductLookupDto(
            row.Field<int>("ProductId"),
            row.Field<string>("Barcode") ?? "",
            row.Field<string>("ProductName") ?? "",
            row.Field<decimal>("Price"),
            row.Field<int>("StockQuantity"))).ToList();
        return Ok(new DisconnectedProductsResponse(products.Count, DateTimeOffset.Now, products));
    }

    [HttpGet("filter-stock")]
    public async Task<ActionResult<IReadOnlyList<ProductLookupDto>>> FilterStock(
        [FromQuery] int minStock, CancellationToken cancellationToken)
    {
        if (minStock < 0)
            return BadRequest(new { message = "minStock phải lớn hơn hoặc bằng 0." });

        const string sql = """
            SELECT ProductId, Barcode, ProductName, Price, StockQuantity
            FROM Products
            WHERE StockQuantity <= @MinStock
            ORDER BY StockQuantity, ProductName;
            """;
        var products = new List<ProductLookupDto>();
        await using var connection = new SqlConnection(ConnectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@MinStock", SqlDbType.Int).Value = minStock;
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            products.Add(ReadProduct(reader));
        return Ok(products);
    }

    [HttpGet("category-counts")]
    public ActionResult<IReadOnlyList<CategoryProductCountDto>> GetCategoryCounts()
    {
        const string sql = """
            SELECT c.CategoryId, c.CategoryName, COUNT(p.ProductId) AS Total
            FROM Categories AS c
            LEFT JOIN Products AS p ON p.CategoryId = c.CategoryId
            GROUP BY c.CategoryId, c.CategoryName
            ORDER BY c.CategoryId;
            """;
        var table = new DataTable("CategoryProductCounts");
        using (var connection = new SqlConnection(ConnectionString))
        using (var command = new SqlCommand(sql, connection))
        using (var adapter = new SqlDataAdapter(command))
            adapter.Fill(table);

        var result = table.AsEnumerable().Select(row => new CategoryProductCountDto(
            row.Field<int>("CategoryId"),
            row.Field<string>("CategoryName") ?? "",
            row.Field<int>("Total"))).ToList();
        return Ok(result);
    }

    private static ProductLookupDto ReadProduct(SqlDataReader reader) => new(
        reader.GetInt32(0), reader.GetString(1), reader.GetString(2),
        reader.GetDecimal(3), reader.GetInt32(4));
}

public sealed record ProductLookupDto(int ProductId, string Barcode, string ProductName, decimal Price, int StockQuantity);
public sealed record DisconnectedProductsResponse(int TotalLoaded, DateTimeOffset CachedAt, IReadOnlyList<ProductLookupDto> Data);
public sealed record CategoryProductCountDto(int CategoryId, string CategoryName, int Total);
