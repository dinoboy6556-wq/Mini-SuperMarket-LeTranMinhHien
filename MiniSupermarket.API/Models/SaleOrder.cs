using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models;

public class SaleOrder
{
    public int Id { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    [StringLength(50)] public string CashierUsername { get; set; } = "";
    public int? CustomerId { get; set; }
    public decimal Total { get; set; }
    // Lưu số điểm thực cộng để hủy hóa đơn có thể hoàn tác chính xác.
    public int RewardPointsAwarded { get; set; }
    // Hóa đơn mẫu lịch sử không trừ kho, còn hóa đơn bán thực tế thì có.
    public bool InventoryWasDeducted { get; set; } = true;
    public ICollection<OrderDetail> Details { get; set; } = new List<OrderDetail>();
}

public class OrderDetail
{
    public int Id { get; set; }
    public int SaleOrderId { get; set; }
    [JsonIgnore] public SaleOrder? SaleOrder { get; set; }
    public int ProductId { get; set; }
    [StringLength(150)] public string ProductName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}
