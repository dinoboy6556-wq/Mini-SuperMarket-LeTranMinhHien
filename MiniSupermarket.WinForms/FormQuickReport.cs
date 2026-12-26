namespace MiniSupermarket.WinForms;

public sealed class FormQuickReport : Form
{
    private readonly DateTimePicker date = new() { Format = DateTimePickerFormat.Short };
    private readonly DateTimePicker fromDate = new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(-30) };
    private readonly DateTimePicker toDate = new() { Format = DateTimePickerFormat.Short };
    private readonly Label orders = new(), revenue = new(), best = new();
    private readonly Label dateRangeSummary = new() { Dock = DockStyle.Top, Height = 56, ForeColor = WorkspaceUi.Forest, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
    private readonly DataGridView cashierGrid = WorkspaceUi.Grid(), topProductsGrid = WorkspaceUi.Grid();

    public FormQuickReport()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(8), BackColor = WorkspaceUi.Canvas };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var tools = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10, 5, 0, 0), WrapContents = false };
        tools.Controls.AddRange([
            new Label { Text = "Ngày", AutoSize = true, Padding = new Padding(0, 8, 0, 0) },
            date,
            WorkspaceUi.Button("Báo cáo ngày", LoadDailyAsync)
        ]);
        var tabs = new TabControl { Dock = DockStyle.Fill };
        var dailyTab = new TabPage("Theo ngày") { BackColor = WorkspaceUi.Canvas };
        var cashierTab = new TabPage("Theo thu ngân") { BackColor = WorkspaceUi.Canvas };
        var rangeTab = new TabPage("Khoảng ngày") { BackColor = WorkspaceUi.Canvas };
        var topTab = new TabPage("Top 5 sản phẩm") { BackColor = WorkspaceUi.Canvas };
        tabs.TabPages.AddRange([dailyTab, cashierTab, rangeTab, topTab]);

        var cards = new TableLayoutPanel { Dock = DockStyle.Top, Height = 166, ColumnCount = 3, Padding = new Padding(4) };
        for (int i = 0; i < 3; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        AddCard(cards, 0, "Tổng số hóa đơn", orders, WorkspaceUi.Forest);
        AddCard(cards, 1, "Tổng doanh thu", revenue, WorkspaceUi.Primary);
        AddCard(cards, 2, "Mặt hàng bán chạy", best, Color.FromArgb(119, 87, 42));
        dailyTab.Controls.Add(new Label { Text = "Số liệu được tính theo ngày Việt Nam.", Dock = DockStyle.Top,
            Height = 45, ForeColor = WorkspaceUi.Muted, Padding = new Padding(8, 8, 0, 0) });
        dailyTab.Controls.Add(cards);

        var cashierRoot = MakeReportPanel();
        cashierGrid.Columns.AddRange(
            TextColumn("CashierUsername", "Tài khoản thu ngân", 130),
            NumberColumn("TotalOrders", "Số hóa đơn", 80),
            NumberColumn("TotalRevenue", "Doanh thu", 110, "N0"),
            NumberColumn("TotalPointsAwarded", "Điểm đã cộng", 90));
        cashierRoot.Controls.Add(cashierGrid, 0, 1);
        cashierRoot.Controls.Add(MakeToolbar("Báo cáo doanh thu theo từng thu ngân", LoadCashierRevenueAsync), 0, 0);
        cashierTab.Controls.Add(cashierRoot);

        var rangeRoot = MakeReportPanel();
        var rangeTools = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10, 5, 0, 0), WrapContents = false };
        rangeTools.Controls.AddRange([
            new Label { Text = "Từ", AutoSize = true, Padding = new Padding(0, 8, 0, 0) }, fromDate,
            new Label { Text = "Đến", AutoSize = true, Padding = new Padding(0, 8, 0, 0) }, toDate,
            WorkspaceUi.Button("Xem khoảng ngày", LoadDateRangeAsync)
        ]);
        rangeRoot.Controls.Add(dateRangeSummary, 0, 1);
        rangeRoot.Controls.Add(rangeTools, 0, 0);
        rangeTab.Controls.Add(rangeRoot);

        var topRoot = MakeReportPanel();
        topProductsGrid.Columns.AddRange(
            NumberColumn("ProductId", "Mã sản phẩm", 75),
            TextColumn("ProductName", "Tên sản phẩm", 200),
            NumberColumn("QuantitySold", "Đã bán", 85),
            NumberColumn("Revenue", "Doanh thu", 115, "N0"));
        topRoot.Controls.Add(topProductsGrid, 0, 1);
        topRoot.Controls.Add(MakeToolbar("Năm sản phẩm bán chạy nhất", LoadTopProductsAsync), 0, 0);
        topTab.Controls.Add(topRoot);

        root.Controls.Add(tools, 0, 0);
        root.Controls.Add(tabs, 0, 1);
        Controls.Add(root);
        tabs.SelectedIndexChanged += async (_, _) =>
        {
            if (tabs.SelectedTab == cashierTab) await WorkspaceUi.RunAsync(LoadCashierRevenueAsync);
            else if (tabs.SelectedTab == topTab) await WorkspaceUi.RunAsync(LoadTopProductsAsync);
        };
        Load += async (_, _) => await WorkspaceUi.RunAsync(LoadDailyAsync);
    }

    private static TableLayoutPanel MakeReportPanel()
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(6) };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        return panel;
    }

    private static Control MakeToolbar(string title, Func<Task> action)
    {
        var bar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, BackColor = Color.White, Padding = new Padding(10, 5, 8, 5) };
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bar.Controls.Add(new Label { Text = title, Dock = DockStyle.Fill, ForeColor = WorkspaceUi.Forest,
            Font = new Font("Segoe UI", 10, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
        bar.Controls.Add(WorkspaceUi.Button("Tải báo cáo", action), 1, 0);
        return bar;
    }

    private static DataGridViewTextBoxColumn TextColumn(string property, string caption, int weight) =>
        new() { DataPropertyName = property, Name = property, HeaderText = caption, FillWeight = weight };

    private static DataGridViewTextBoxColumn NumberColumn(string property, string caption, int weight, string? format = null) =>
        new() { DataPropertyName = property, Name = property, HeaderText = caption, FillWeight = weight,
            DefaultCellStyle = { Format = format ?? "N0" } };

    private static void AddCard(TableLayoutPanel parent, int column, string title, Label value, Color color)
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = color, Margin = new Padding(5), Padding = new Padding(14) };
        var caption = new Label { Text = title, ForeColor = Color.White, Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 11, FontStyle.Bold) };
        value.Text = "—"; value.ForeColor = Color.White; value.Dock = DockStyle.Fill; value.Font = new Font("Segoe UI", 19, FontStyle.Bold);
        panel.Controls.Add(value); panel.Controls.Add(caption); parent.Controls.Add(panel, column, 0);
    }

    private async Task LoadDailyAsync()
    {
        var result = await WorkspaceUi.GetAsync<ReportResult>($"reports/daily?date={date.Value:yyyy-MM-dd}");
        orders.Text = result.TotalOrders.ToString("N0");
        revenue.Text = $"{result.TotalRevenue:N0} đ";
        best.Text = result.BestSeller is null ? "Chưa có" : $"{result.BestSeller} ({result.BestQuantity})";
    }

    private async Task LoadCashierRevenueAsync()
    {
        cashierGrid.DataSource = await WorkspaceUi.GetAsync<List<CashierRevenueResult>>("reports/revenue-by-cashier");
    }

    private async Task LoadDateRangeAsync()
    {
        if (toDate.Value.Date < fromDate.Value.Date) throw new InvalidOperationException("Ngày kết thúc phải bằng hoặc sau ngày bắt đầu.");
        var result = await WorkspaceUi.GetAsync<DateRangeResult>($"reports/revenue-by-date-range?fromDate={fromDate.Value:yyyy-MM-dd}&toDate={toDate.Value:yyyy-MM-dd}");
        dateRangeSummary.Text = $"{result.FromDate:dd/MM/yyyy} – {result.ToDate:dd/MM/yyyy}\n{result.TotalOrders:N0} hóa đơn  ·  {result.TotalRevenue:N0} đ  ·  {result.TotalPointsAwarded:N0} điểm thưởng";
    }

    private async Task LoadTopProductsAsync()
    {
        topProductsGrid.DataSource = await WorkspaceUi.GetAsync<List<TopProductResult>>("reports/top-products");
    }

    public class ReportResult { public int TotalOrders { get; set; } public decimal TotalRevenue { get; set; } public string? BestSeller { get; set; } public int BestQuantity { get; set; } }
    public class CashierRevenueResult { public string CashierUsername { get; set; } = ""; public int TotalOrders { get; set; } public decimal TotalRevenue { get; set; } public int TotalPointsAwarded { get; set; } }
    public class DateRangeResult { public int TotalOrders { get; set; } public decimal TotalRevenue { get; set; } public int TotalPointsAwarded { get; set; } public DateOnly FromDate { get; set; } public DateOnly ToDate { get; set; } }
    public class TopProductResult { public int ProductId { get; set; } public string ProductName { get; set; } = ""; public int QuantitySold { get; set; } public decimal Revenue { get; set; } }
}
