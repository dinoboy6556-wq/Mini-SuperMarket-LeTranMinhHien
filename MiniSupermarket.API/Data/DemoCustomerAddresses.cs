using Microsoft.EntityFrameworkCore;

namespace MiniSupermarket.API.Data;

// Địa chỉ minh họa cho bài thực hành, không phải địa chỉ đã xác minh của khách hàng.
internal static class DemoCustomerAddresses
{
    private static readonly string[] Addresses =
    [
        "40 Lê Thánh Tôn, phường Sài Gòn, Thành phố Hồ Chí Minh",
        "75 Trần Quốc Thảo, phường Xuân Hòa, Thành phố Hồ Chí Minh",
        "132 Lê Văn Duyệt, phường Gia Định, Thành phố Hồ Chí Minh",
        "28 Phùng Khắc Khoan, phường Tân Định, Thành phố Hồ Chí Minh",
        "80 Bà Huyện Thanh Quan, phường Nhiêu Lộc, Thành phố Hồ Chí Minh",
        "611/22 Điện Biên Phủ, phường Bàn Cờ, Thành phố Hồ Chí Minh",
        "460 An Dương Vương, phường Chợ Quán, Thành phố Hồ Chí Minh",
        "778 Trần Hưng Đạo, phường An Đông, Thành phố Hồ Chí Minh",
        "277 Hải Thượng Lãn Ông, phường Chợ Lớn, Thành phố Hồ Chí Minh",
        "152 Tháp Mười, phường Bình Tây, Thành phố Hồ Chí Minh",
        "110 Nguyễn Trãi, phường Bến Thành, Thành phố Hồ Chí Minh",
        "8 Phan Đăng Lưu, phường Bình Thạnh, Thành phố Hồ Chí Minh",
        "92 Phan Đăng Lưu, phường Đức Nhuận, Thành phố Hồ Chí Minh",
        "65 Nguyễn Đình Chính, phường Cầu Kiệu, Thành phố Hồ Chí Minh",
        "157 Nguyễn Văn Trỗi, phường Phú Nhuận, Thành phố Hồ Chí Minh",
        "289 Lê Văn Sỹ, phường Tân Sơn Hòa, Thành phố Hồ Chí Minh",
        "288 Âu Cơ, phường Bảy Hiền, Thành phố Hồ Chí Minh",
        "330 Quang Trung, phường Gò Vấp, Thành phố Hồ Chí Minh"
    ];

    internal static string ForIndex(int index) => Addresses[index];

    internal static async Task UpdateLegacyAsync(SupermarketDbContext db, CancellationToken cancellationToken)
    {
        var legacy = new List<(string Phone, string Address, int Index)>
        {
            ("0901122334", "Quận 1, TP. HCM", 0),
            ("0918877665", "Quận 3, TP. HCM", 1),
            ("0983344556", "Quận Bình Thạnh, TP. HCM", 2)
        };
        for (int i = 0; i < 15; i++)
            legacy.Add(($"090700{i + 1:D4}", $"Quận {i + 1}, TP. HCM", i + 3));

        foreach (var (phone, oldAddress, index) in legacy)
        {
            string address = ForIndex(index);
            await db.Customers.Where(c => c.PhoneNumber == phone && c.Address == oldAddress)
                .ExecuteUpdateAsync(setters => setters.SetProperty(c => c.Address, address), cancellationToken);
        }
    }
}
