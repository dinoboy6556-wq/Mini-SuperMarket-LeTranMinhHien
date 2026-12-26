namespace MiniSupermarket.WinForms;

public sealed class FormOrderHistory : Form
{
    private readonly DataGridView orders = WorkspaceUi.Grid(), lines = WorkspaceUi.Grid();
    private readonly Label summary = new() { Dock = DockStyle.Fill, ForeColor = WorkspaceUi.Forest, TextAlign = ContentAlignment.MiddleLeft };
    private readonly Label pageLabel = new() { AutoSize = true, ForeColor = WorkspaceUi.Muted, Padding = new Padding(8, 8, 8, 0) };
    private readonly Button previous, next;
    private int page = 1, total, selectionVersion;
    private const int PageSize = 50;

    public FormOrderHistory()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(8), BackColor = WorkspaceUi.Canvas };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        var tools = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, WrapContents = false };
        previous = new Button { Text = "Trang trước", AutoSize = true, Height = 36 };
        next = new Button { Text = "Trang sau", AutoSize = true, Height = 36 };
        WorkspaceUi.StyleButton(previous);
        WorkspaceUi.StyleButton(next);
        previous.Enabled = next.Enabled = false;
        previous.Click += async (_, _) => await NavigateAsync(-1);
        next.Click += async (_, _) => await NavigateAsync(1);
        tools.Controls.AddRange([
            WorkspaceUi.Button("Tải lại", LoadPageAsync),
            WorkspaceUi.Button("Hủy hóa đơn", CancelSelectedAsync),
            previous, next, pageLabel
        ]);
        ConfigureGrid(orders, ("Id", "Mã hóa đơn", 75), ("LocalTime", "Thời gian", 145),
            ("CashierUsername", "Thu ngân", 100), ("CustomerName", "Khách hàng", 140),
            ("ItemCount", "Số lượng", 70), ("Total", "Tổng tiền", 110));
        ConfigureGrid(lines, ("ProductId", "Mã hàng", 70), ("ProductName", "Sản phẩm", 180),
            ("UnitPrice", "Đơn giá", 100), ("Quantity", "Số lượng", 70), ("LineTotal", "Thành tiền", 110));
        var detailHeader = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(8, 0, 8, 0) };
        detailHeader.Controls.Add(summary);
        root.Controls.Add(tools, 0, 0);
        root.Controls.Add(orders, 0, 1);
        root.Controls.Add(detailHeader, 0, 2);
        root.Controls.Add(lines, 0, 3);
        Controls.Add(root);
        orders.CellClick += async (_, e) =>
        {
            if (e.RowIndex >= 0 && orders.Rows[e.RowIndex].DataBoundItem is OrderRow row)
                await WorkspaceUi.RunAsync(() => LoadDetailAsync(row.Id));
        };
        Load += async (_, _) => await WorkspaceUi.RunAsync(LoadPageAsync);
    }

    private static void ConfigureGrid(DataGridView grid, params (string Property, string Caption, int Weight)[] columns)
    {
        grid.AutoGenerateColumns = false;
        foreach (var (property, caption, weight) in columns)
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = property, Name = property,
                HeaderText = caption, FillWeight = weight });
        foreach (string money in new[] { "Total", "UnitPrice", "LineTotal" })
            if (grid.Columns[money] is { } column) column.DefaultCellStyle.Format = "N0";
    }

    private async Task LoadPageAsync()
    {
        var result = await WorkspaceUi.GetAsync<OrderPage>($"orders?page={page}&pageSize={PageSize}");
        if (IsDisposed) return;
        total = result.Total;
        orders.DataSource = result.Items;
        pageLabel.Text = $"Trang {page}/{Math.Max(1, (total + PageSize - 1) / PageSize)} · {total} hóa đơn";
        previous.Enabled = page > 1;
        next.Enabled = page * PageSize < total;
        if (result.Items.Count > 0) await LoadDetailAsync(result.Items[0].Id);
        else { selectionVersion++; lines.DataSource = null; summary.Text = "Chưa có hóa đơn."; }
    }

    private async Task NavigateAsync(int direction)
    {
        int target = page + direction;
        if (target < 1 || (target - 1) * PageSize >= total) return;
        previous.Enabled = next.Enabled = false;
        int oldPage = page;
        page = target;
        await WorkspaceUi.RunAsync(async () =>
        {
            try { await LoadPageAsync(); }
            catch { page = oldPage; throw; }
        });
        previous.Enabled = page > 1;
        next.Enabled = page * PageSize < total;
    }

    private async Task LoadDetailAsync(int id)
    {
        int version = ++selectionVersion;
        lines.DataSource = null;
        summary.Text = $"Đang tải hóa đơn #{id}...";
        var detail = await WorkspaceUi.GetAsync<OrderDetail>($"orders/{id}");
        if (IsDisposed || version != selectionVersion) return;
        lines.DataSource = detail.Details;
        summary.Text = $"Hóa đơn #{detail.Id}  ·  {detail.LocalTime}  ·  {detail.CustomerName ?? "Khách vãng lai"}  ·  {detail.Total:N0} đ";
    }

    private async Task CancelSelectedAsync()
    {
        if (orders.CurrentRow?.DataBoundItem is not OrderRow selected)
            throw new InvalidOperationException("Chọn hóa đơn cần hủy.");
        if (MessageBox.Show($"Hủy hóa đơn #{selected.Id} và hoàn tác tồn kho, điểm thưởng?",
                "Xác nhận hủy hóa đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;
        await WorkspaceUi.SendAsync<bool>(HttpMethod.Delete, $"orders/{selected.Id}");
        await LoadPageAsync();
    }

    public class OrderPage { public int Total { get; set; } public List<OrderRow> Items { get; set; } = []; }
    public class OrderRow
    {
        public int Id { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public string LocalTime => CreatedAtUtc.AddHours(7).ToString("dd/MM/yyyy HH:mm");
        public string CashierUsername { get; set; } = "";
        public string? CustomerName { get; set; }
        public int ItemCount { get; set; }
        public decimal Total { get; set; }
    }
    public class OrderDetail : OrderRow { public List<Line> Details { get; set; } = []; }
    public class Line
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal { get; set; }
    }
}
