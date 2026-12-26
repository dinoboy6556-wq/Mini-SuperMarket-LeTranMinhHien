using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace MiniSupermarket.API.Controllers;

[ApiController, Route("api/inventory-transactions"), Authorize(Roles = "Admin,Warehouse")]
public sealed class InventoryTransactionsController(IConfiguration configuration) : ControllerBase
{
    private string ConnectionString => configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Chưa cấu hình ConnectionStrings:DefaultConnection.");

    // Buổi 5: thao tác chuyển kho chỉ được ghi nhận khi cả hai cập nhật thành công.
    [HttpPost("transfer")]
    public async Task<IActionResult> Transfer(StockTransferRequest request, CancellationToken cancellationToken)
    {
        if (request.FromProductId <= 0 || request.ToProductId <= 0 || request.FromProductId == request.ToProductId || request.Quantity <= 0)
            return BadRequest(new { message = "Mã sản phẩm phải hợp lệ, khác nhau và số lượng phải lớn hơn 0." });

        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            await using (var take = new SqlCommand("""
                UPDATE dbo.Products WITH (UPDLOCK, HOLDLOCK)
                SET StockQuantity = StockQuantity - @Quantity
                WHERE ProductId = @ProductId AND StockQuantity >= @Quantity;
                """, connection, transaction))
            {
                take.Parameters.Add("@ProductId", SqlDbType.Int).Value = request.FromProductId;
                take.Parameters.Add("@Quantity", SqlDbType.Int).Value = request.Quantity;
                if (await take.ExecuteNonQueryAsync(cancellationToken) != 1)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    return Conflict(new { message = "Không tìm thấy sản phẩm nguồn hoặc tồn kho không đủ." });
                }
            }

            await using (var add = new SqlCommand("""
                UPDATE dbo.Products WITH (UPDLOCK, HOLDLOCK)
                SET StockQuantity = StockQuantity + @Quantity
                WHERE ProductId = @ProductId AND StockQuantity <= 2147483647 - @Quantity;
                """, connection, transaction))
            {
                add.Parameters.Add("@ProductId", SqlDbType.Int).Value = request.ToProductId;
                add.Parameters.Add("@Quantity", SqlDbType.Int).Value = request.Quantity;
                if (await add.ExecuteNonQueryAsync(cancellationToken) != 1)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    return Conflict(new { message = "Không tìm thấy sản phẩm đích hoặc tồn kho vượt giới hạn; đã hoàn tác." });
                }
            }

            await transaction.CommitAsync(cancellationToken);
            return Ok(new { message = "Đã chuyển tồn kho trong một giao dịch." });
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            await transaction.RollbackAsync(CancellationToken.None);
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "Chuyển tồn kho thất bại. Giao dịch đã được hoàn tác." });
        }
    }
}

public sealed class StockTransferRequest
{
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
    public int Quantity { get; set; }
}
