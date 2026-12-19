namespace MiniSupermarket.WinForms;

public sealed class FormQuickReport : Form
{
    private readonly DateTimePicker date = new() { Format = DateTimePickerFormat.Short };
    private readonly Label orders = new(), revenue = new(), best = new();

    public FormQuickReport()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(16) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 55)); root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var tools = new FlowLayoutPanel { Dock = DockStyle.Fill };
        tools.Controls.AddRange([new Label { Text = "Ngày báo cáo", AutoSize = true, Padding = new Padding(0, 8, 0, 0) }, date, WorkspaceUi.Button("Xem báo cáo", LoadAsync)]);
        var cards = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3 };
        for (int i = 0; i < 3; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        AddCard(cards, 0, "Tổng số hóa đơn", orders, Color.FromArgb(37, 99, 235));
        AddCard(cards, 1, "Tổng doanh thu", revenue, Color.FromArgb(22, 130, 85));
        AddCard(cards, 2, "Mặt hàng bán chạy", best, Color.FromArgb(126, 70, 180));
        root.Controls.Add(tools, 0, 0); root.Controls.Add(cards, 0, 1); Controls.Add(root);
        Load += async (_, _) => await WorkspaceUi.RunAsync(LoadAsync);
    }

    private static void AddCard(TableLayoutPanel parent, int column, string title, Label value, Color color)
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = color, Margin = new Padding(5), Padding = new Padding(14) };
        var caption = new Label { Text = title, ForeColor = Color.White, Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 11, FontStyle.Bold) };
        value.Text = "—"; value.ForeColor = Color.White; value.Dock = DockStyle.Fill; value.Font = new Font("Segoe UI", 19, FontStyle.Bold);
        panel.Controls.Add(value); panel.Controls.Add(caption); parent.Controls.Add(panel, column, 0);
    }

    private async Task LoadAsync()
    {
        var result = await WorkspaceUi.GetAsync<ReportResult>($"reports/daily?date={date.Value:yyyy-MM-dd}");
        orders.Text = result.TotalOrders.ToString("N0"); revenue.Text = $"{result.TotalRevenue:N0} đ";
        best.Text = result.BestSeller is null ? "Chưa có" : $"{result.BestSeller} ({result.BestQuantity})";
    }
    public class ReportResult { public int TotalOrders { get; set; } public decimal TotalRevenue { get; set; } public string? BestSeller { get; set; } public int BestQuantity { get; set; } }
}
