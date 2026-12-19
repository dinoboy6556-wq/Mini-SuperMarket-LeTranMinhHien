using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

public static class StaffSeeder
{
    public static async Task SeedAsync(SupermarketDbContext db)
    {
        (string Username, string Name, string Role)[] accounts =
        [
            ("admin01", "Nguyễn Quản Trị", "Admin"), ("admin02", "Trần Giám Đốc", "Admin"),
            ("cashier01", "Lê Thu Ngân", "Cashier"), ("cashier02", "Phạm Bán Hàng", "Cashier"),
            ("cashier03", "Hoàng Thu Ngân", "Cashier"), ("cashier04", "Vũ Thị Quầy", "Cashier"),
            ("cashier05", "Đỗ Bán Lẻ", "Cashier"), ("ware01", "Ngô Quản Kho", "Warehouse"),
            ("ware02", "Bùi Kiểm Kê", "Warehouse"), ("ware03", "Dương Thủ Kho", "Warehouse"),
            ("ware04", "Lý Nhập Hàng", "Warehouse"), ("admin_backup", "Đặng Hỗ Trợ", "Admin"),
            ("cashier06", "Hồ Ca Chiều", "Cashier"), ("ware05", "Trương Vận Chuyển", "Warehouse"),
            ("supervisor", "Mai Giám Sát", "Admin")
        ];
        var existing = (await db.Users.Select(user => user.Username).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var hasher = new PasswordHasher<StaffUser>();
        foreach (var (username, name, role) in accounts)
        {
            if (existing.Contains(username)) continue;
            var user = new StaffUser { Username = username, FullName = name, Role = role };
            user.PasswordHash = hasher.HashPassword(user, "123456");
            db.Users.Add(user);
        }
        await db.SaveChangesAsync();
    }
}
