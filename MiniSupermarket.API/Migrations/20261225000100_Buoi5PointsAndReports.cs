using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations;

public partial class Buoi5PointsAndReports : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "RewardPointsAwarded",
            table: "Orders",
            type: "int",
            nullable: false,
            defaultValue: 0);
        migrationBuilder.AddColumn<bool>(
            name: "InventoryWasDeducted",
            table: "Orders",
            type: "bit",
            nullable: false,
            defaultValue: true);
        migrationBuilder.Sql("""
            UPDATE o
            SET InventoryWasDeducted = 0
            FROM dbo.Orders AS o
            WHERE o.CashierUsername = N'cashier01'
              AND o.CreatedAtUtc >= '2025-01-01T00:00:00'
              AND o.CreatedAtUtc < '2025-02-01T00:00:00'
              AND EXISTS
              (
                  SELECT 1 FROM dbo.OrderDetails AS d
                  JOIN dbo.Products AS p ON p.ProductId = d.ProductId
                  WHERE d.SaleOrderId = o.Id AND p.Barcode LIKE N'893850199%'
              )
              AND NOT EXISTS
              (
                  SELECT 1 FROM dbo.OrderDetails AS d
                  JOIN dbo.Products AS p ON p.ProductId = d.ProductId
                  WHERE d.SaleOrderId = o.Id AND p.Barcode NOT LIKE N'893850199%'
              );
            """);

        migrationBuilder.Sql("""
            CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByCashier
            AS
            BEGIN
                SET NOCOUNT ON;
                SELECT u.Username AS CashierUsername, COUNT(o.Id) AS TotalOrders,
                    COALESCE(SUM(o.Total), CONVERT(decimal(18,2), 0)) AS TotalRevenue,
                    COALESCE(SUM(o.RewardPointsAwarded), 0) AS TotalPointsAwarded
                FROM dbo.Users AS u
                LEFT JOIN dbo.Orders AS o ON o.CashierUsername = u.Username
                WHERE u.Role = N'Cashier'
                GROUP BY u.Username
                ORDER BY TotalRevenue DESC, u.Username;
            END;
            """);

        migrationBuilder.Sql("""
            CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByDateRange
                @FromDate datetime2,
                @ToDate datetime2
            AS
            BEGIN
                SET NOCOUNT ON;
                SELECT COUNT(*) AS TotalOrders,
                    COALESCE(SUM(o.Total), CONVERT(decimal(18,2), 0)) AS TotalRevenue,
                    COALESCE(SUM(o.RewardPointsAwarded), 0) AS TotalPointsAwarded
                FROM dbo.Orders AS o
                WHERE o.CreatedAtUtc >= @FromDate AND o.CreatedAtUtc < @ToDate;
            END;
            """);

        migrationBuilder.Sql("""
            CREATE OR ALTER PROCEDURE dbo.sp_GetTop5SellingProducts
            AS
            BEGIN
                SET NOCOUNT ON;
                SELECT TOP (5) d.ProductId, d.ProductName,
                    SUM(d.Quantity) AS QuantitySold,
                    SUM(d.UnitPrice * d.Quantity) AS Revenue
                FROM dbo.OrderDetails AS d
                GROUP BY d.ProductId, d.ProductName
                ORDER BY SUM(d.Quantity) DESC, d.ProductName;
            END;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_GetTop5SellingProducts;");
        migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_GetRevenueByDateRange;");
        migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_GetRevenueByCashier;");
        migrationBuilder.DropColumn(name: "RewardPointsAwarded", table: "Orders");
        migrationBuilder.DropColumn(name: "InventoryWasDeducted", table: "Orders");
    }
}
