CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByCashier
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.Username AS CashierUsername,
        COUNT(o.Id) AS TotalOrders,
        COALESCE(SUM(o.Total), CONVERT(decimal(18, 2), 0)) AS TotalRevenue,
        COALESCE(SUM(o.RewardPointsAwarded), 0) AS TotalPointsAwarded
    FROM dbo.Users AS u
    LEFT JOIN dbo.Orders AS o ON o.CashierUsername = u.Username
    WHERE u.Role = N'Cashier'
    GROUP BY u.Username
    ORDER BY TotalRevenue DESC, u.Username;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByDateRange
    @FromDate datetime2,
    @ToDate datetime2
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        COUNT(*) AS TotalOrders,
        COALESCE(SUM(o.Total), CONVERT(decimal(18, 2), 0)) AS TotalRevenue,
        COALESCE(SUM(o.RewardPointsAwarded), 0) AS TotalPointsAwarded
    FROM dbo.Orders AS o
    WHERE o.CreatedAtUtc >= @FromDate
      AND o.CreatedAtUtc < @ToDate;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetTop5SellingProducts
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (5)
        d.ProductId,
        d.ProductName,
        SUM(d.Quantity) AS QuantitySold,
        SUM(d.UnitPrice * d.Quantity) AS Revenue
    FROM dbo.OrderDetails AS d
    GROUP BY d.ProductId, d.ProductName
    ORDER BY SUM(d.Quantity) DESC, d.ProductName;
END;
GO
