using System.Data;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

// Dữ liệu minh họa cho bài thực hành. Các khóa tự nhiên giúp chạy lại an toàn.
public static class DemoDataSeeder
{
    public static async Task SeedAsync(SupermarketDbContext db, CancellationToken cancellationToken = default)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        (string Name, string Description)[] categories =
        [
            ("Gia vị tự nhiên", "Gia vị và nước chấm"),
            ("Dầu thực vật", "Dầu ăn từ các loại hạt"),
            ("Sữa chua và lên men", "Sản phẩm lên men dùng lạnh"),
            ("Bánh và đồ ăn nhẹ", "Bánh dinh dưỡng và đồ ăn nhẹ"),
            ("Mật ong và siro", "Chất tạo ngọt từ thiên nhiên"),
            ("Thảo mộc khô", "Lá và hoa dùng pha trà"),
            ("Thực phẩm sơ chế", "Rau củ đã sơ chế"),
            ("Đồ hộp thực vật", "Đậu và rau củ đóng hộp"),
            ("Nguyên liệu làm bánh", "Bột và nguyên liệu làm bánh"),
            ("Hạt giống và mầm", "Rau mầm và hạt giống")
        ];
        var categoryMap = (await db.Categories.ToListAsync(cancellationToken))
            .GroupBy(c => c.CategoryName, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        foreach (var (name, description) in categories)
        {
            if (categoryMap.ContainsKey(name)) continue;
            var category = new Category { CategoryName = name, Description = description };
            db.Categories.Add(category);
            categoryMap.Add(name, category);
        }
        await db.SaveChangesAsync(cancellationToken);

        (string Name, int Category, decimal Price, decimal Cost, string Unit)[] products =
        [
            ("Nước tương lên men", 0, 39000, 26000, "chai"),
            ("Muối biển hạt", 0, 24000, 15000, "túi"),
            ("Dầu mè nguyên chất", 1, 95000, 68000, "chai"),
            ("Dầu đậu phộng", 1, 78000, 54000, "chai"),
            ("Sữa chua hạt điều", 2, 32000, 21000, "hộp"),
            ("Sữa chua dừa", 2, 29000, 18000, "hộp"),
            ("Bánh gạo lứt rong biển", 3, 35000, 22000, "gói"),
            ("Hạt bí rang", 3, 59000, 39000, "túi"),
            ("Mật ong rừng", 4, 129000, 92000, "lọ"),
            ("Siro thốt nốt", 4, 69000, 47000, "chai"),
            ("Trà hoa cúc", 5, 49000, 32000, "hộp"),
            ("Rau củ trộn sơ chế", 6, 33000, 22000, "khay"),
            ("Đậu gà đóng hộp", 7, 42000, 28000, "hộp"),
            ("Bột hạnh nhân", 8, 89000, 61000, "túi"),
            ("Rau mầm cải", 9, 27000, 17000, "khay")
        ];
        var productMap = (await db.Products.ToListAsync(cancellationToken))
            .ToDictionary(p => p.Barcode, StringComparer.OrdinalIgnoreCase);
        var demoProducts = new List<Product>();
        for (int i = 0; i < products.Length; i++)
        {
            string barcode = DemoBarcode(i + 1);
            if (!productMap.TryGetValue(barcode, out var product))
            {
                var item = products[i];
                product = new Product
                {
                    Barcode = barcode, ProductName = item.Name, CategoryId = categoryMap[categories[item.Category].Name].CategoryId,
                    Price = item.Price, CostPrice = item.Cost, Unit = item.Unit,
                    StockQuantity = 20 + i * 2, MinStockQuantity = 5
                };
                db.Products.Add(product);
                productMap.Add(barcode, product);
            }
            demoProducts.Add(product);
        }

        string[] names =
        [
            "Phạm Thu Hà", "Võ Minh Khang", "Đặng Ngọc Linh", "Bùi Anh Tuấn", "Hoàng Thảo Vy",
            "Ngô Hải Nam", "Dương Bảo Ngọc", "Lý Quốc Bảo", "Trương Mai Anh", "Đỗ Thanh Tâm",
            "Hồ Nhật Minh", "Phan Khánh An", "Vũ Thu Trang", "Mai Đức Long", "Đinh Ngọc Trâm"
        ];
        var customers = (await db.Customers.ToListAsync(cancellationToken))
            .ToDictionary(c => c.PhoneNumber, StringComparer.OrdinalIgnoreCase);
        var demoCustomers = new List<Customer>();
        for (int i = 0; i < names.Length; i++)
        {
            string phone = $"090700{i + 1:D4}";
            if (!customers.TryGetValue(phone, out var customer))
            {
                customer = new Customer
                {
                    CustomerName = names[i], PhoneNumber = phone, Address = DemoCustomerAddresses.ForIndex(i + 3),
                    RewardPoints = i * 15, MembershipRank = i >= 10 ? "Vàng" : i >= 5 ? "Bạc" : "Chuẩn"
                };
                db.Customers.Add(customer);
                customers.Add(phone, customer);
            }
            demoCustomers.Add(customer);
        }
        await db.SaveChangesAsync(cancellationToken);
        await DemoCustomerAddresses.UpdateLegacyAsync(db, cancellationToken);

        // Hóa đơn lịch sử minh họa, không trừ tồn kho hiện tại.
        var existingDates = (await db.Orders.Where(o => o.CashierUsername == "cashier01" &&
                o.CreatedAtUtc >= new DateTime(2025, 1, 1) && o.CreatedAtUtc < new DateTime(2025, 2, 1))
            .Select(o => o.CreatedAtUtc).ToListAsync(cancellationToken)).ToHashSet();
        for (int i = 0; i < 15; i++)
        {
            var date = new DateTime(2025, 1, i + 1, 3, 17, 0, DateTimeKind.Utc);
            if (existingDates.Contains(date)) continue;
            var order = new SaleOrder
            {
                CreatedAtUtc = date,
                CashierUsername = "cashier01",
                CustomerId = demoCustomers[i].CustomerId,
                InventoryWasDeducted = false
            };
            foreach (int index in new[] { i, (i + 4) % demoProducts.Count })
            {
                var product = demoProducts[index];
                int quantity = 1 + i % 3;
                order.Details.Add(new OrderDetail { ProductId = product.ProductId, ProductName = product.ProductName,
                    UnitPrice = product.Price, Quantity = quantity });
                order.Total += product.Price * quantity;
            }
            db.Orders.Add(order);
        }
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private static string DemoBarcode(int number)
    {
        string prefix = $"893850199{number:D3}";
        int sum = prefix.Select((digit, index) => (digit - '0') * (index % 2 == 0 ? 1 : 3)).Sum();
        return prefix + ((10 - sum % 10) % 10).ToString();
    }
}
