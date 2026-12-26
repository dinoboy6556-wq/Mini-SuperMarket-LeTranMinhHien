using System.Drawing.Printing;

namespace MiniSupermarket.WinForms;

public sealed class FormPOS : Form
{
    private readonly TextBox search = new() { PlaceholderText = "Quét mã vạch hoặc nhập tên", Width = 230 };
    private readonly TextBox phone = new() { PlaceholderText = "Để trống nếu khách vãng lai" };
    private readonly NumericUpDown quantity = new() { Minimum = 1, Maximum = 100000, Value = 1 };
    private readonly NumericUpDown cash = new() { Maximum = 1000000000000m, ThousandsSeparator = true };
    private readonly DataGridView catalog = WorkspaceUi.Grid(), cartGrid = WorkspaceUi.Grid();
    private readonly Label total = new() { Text = "Tổng tiền  0 đ", AutoSize = true, Font = new Font("Segoe UI", 15, FontStyle.Bold) };
    private readonly Label change = new() { AutoSize = true };
    private readonly List<CartLine> cart = new();

    public FormPOS()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(8) };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52)); root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
        var left = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); left.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); left.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        var searchBar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        searchBar.Controls.AddRange([search, WorkspaceUi.Button("Tìm", () => SearchAsync(false))]);
        var addBar = new FlowLayoutPanel { Dock = DockStyle.Fill };
        addBar.Controls.AddRange([new Label { Text = "Số lượng", AutoSize = true, Padding = new Padding(0, 8, 0, 0) }, quantity, WorkspaceUi.Button("Thêm vào giỏ", () => { AddLine(); return Task.CompletedTask; })]);
        left.Controls.Add(searchBar, 0, 0); left.Controls.Add(catalog, 0, 1); left.Controls.Add(addBar, 0, 2);
        var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(8, 0, 0, 0) };
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); right.RowStyles.Add(new RowStyle(SizeType.Absolute, 195));
        var footer = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4, BackColor = Color.White, Padding = new Padding(8) };
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100)); footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        footer.Controls.Add(total, 0, 0); footer.SetColumnSpan(total, 2);
        footer.Controls.Add(new Label { Text = "SĐT khách", Dock = DockStyle.Fill }, 0, 1); footer.Controls.Add(phone, 1, 1);
        footer.Controls.Add(new Label { Text = "Tiền đưa", Dock = DockStyle.Fill }, 0, 2); footer.Controls.Add(cash, 1, 2);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill };
        actions.Controls.AddRange([WorkspaceUi.Button("Bỏ dòng", () => { RemoveLine(); return Task.CompletedTask; }), WorkspaceUi.Button("Thanh toán", CheckoutAsync), change]);
        footer.Controls.Add(actions, 0, 3); footer.SetColumnSpan(actions, 2);
        right.Controls.Add(cartGrid, 0, 0); right.Controls.Add(footer, 0, 1); root.Controls.Add(left, 0, 0); root.Controls.Add(right, 1, 0); Controls.Add(root);
        catalog.CellDoubleClick += async (_, e) => { if (e.RowIndex >= 0) await WorkspaceUi.RunAsync(() => { AddLine(); return Task.CompletedTask; }); };
        search.KeyDown += async (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await WorkspaceUi.RunAsync(() => SearchAsync(true)); } };
        cash.ValueChanged += (_, _) => RefreshCart();
        Load += async (_, _) => await WorkspaceUi.RunAsync(LoadCatalogAsync);
        RefreshCart();
    }

    private async Task LoadCatalogAsync()
    {
        catalog.DataSource = await WorkspaceUi.GetAsync<List<PosProduct>>($"orders/catalog?keyword={Uri.EscapeDataString(search.Text.Trim())}");
    }

    private async Task SearchAsync(bool addScannedBarcode)
    {
        string keyword = search.Text.Trim();
        if (addScannedBarcode && keyword.Length >= 8 && keyword.All(char.IsDigit))
        {
            try
            {
                var product = await WorkspaceUi.GetAsync<PosProduct>($"ado-products/barcode/{Uri.EscapeDataString(keyword)}");
                catalog.DataSource = new List<PosProduct> { product };
                if (catalog.Rows.Count > 0 && catalog.Columns.Count > 0)
                    catalog.CurrentCell = catalog.Rows[0].Cells[0];
                AddLine();
                search.Clear();
                quantity.Value = 1;
                return;
            }
            catch (HttpRequestException ex) when (ex.Message.StartsWith("404:", StringComparison.Ordinal))
            {
                // Nếu không khớp mã vạch, tiếp tục tìm theo tên hoặc chuỗi nhập.
            }
        }
        await LoadCatalogAsync();
    }

    private void AddLine()
    {
        if (catalog.CurrentRow?.DataBoundItem is not PosProduct product) throw new Exception("Chọn sản phẩm trong danh sách.");
        int amount = (int)quantity.Value;
        var line = cart.FirstOrDefault(x => x.ProductId == product.ProductId);
        if ((long)(line?.Quantity ?? 0) + amount > product.StockQuantity) throw new Exception("Số lượng vượt tồn kho.");
        if (line is null) cart.Add(new CartLine { ProductId = product.ProductId, ProductName = product.ProductName, UnitPrice = product.Price, Quantity = amount });
        else line.Quantity += amount;
        RefreshCart();
    }

    private void RemoveLine()
    {
        if (cartGrid.CurrentRow?.DataBoundItem is CartLine line) cart.Remove(line);
        RefreshCart();
    }

    private void RefreshCart()
    {
        cartGrid.DataSource = null; cartGrid.DataSource = cart.ToList();
        decimal amount = cart.Sum(x => x.TotalPrice);
        total.Text = $"Tổng tiền  {amount:N0} đ";
        change.Text = cash.Value >= amount ? $"Trả lại {cash.Value - amount:N0} đ" : "Chưa đủ tiền";
    }

    private async Task CheckoutAsync()
    {
        if (cart.Count == 0) throw new Exception("Giỏ hàng đang trống.");
        if (cash.Value < cart.Sum(x => x.TotalPrice)) throw new Exception("Tiền khách đưa chưa đủ.");
        var receipt = await WorkspaceUi.SendAsync<CheckoutResult>(HttpMethod.Post, "orders/checkout", new
        { CustomerPhone = phone.Text.Trim(), CashReceived = cash.Value, Items = cart.Select(x => new { x.ProductId, x.Quantity, x.UnitPrice }).ToList() });
        var lines = cart.ToList();
        cart.Clear(); phone.Clear(); cash.Value = 0; RefreshCart();
        if (MessageBox.Show($"Hóa đơn #{receipt.Id}\nTổng tiền {receipt.Total:N0} đ\nĐiểm thưởng cộng: {receipt.RewardPointsAwarded:N0}\nTrả lại {receipt.Change:N0} đ\nXem trước bản in?", "Thanh toán thành công", MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            using var document = new PrintDocument();
            document.PrintPage += (_, e) =>
            {
                using var font = new Font("Segoe UI", 11);
                string text = $"NUTRI MART\nHóa đơn #{receipt.Id}\n\n" + string.Join("\n", lines.Select(x => $"{x.ProductName} × {x.Quantity}  {x.TotalPrice:N0} đ")) + $"\n\nTổng: {receipt.Total:N0} đ\nĐiểm thưởng: {receipt.RewardPointsAwarded:N0}\nTrả lại: {receipt.Change:N0} đ";
                e.Graphics?.DrawString(text, font, Brushes.Black, e.MarginBounds);
            };
            using var preview = new PrintPreviewDialog { Document = document }; preview.ShowDialog(this);
        }
        await LoadCatalogAsync();
    }

    public class PosProduct { public int ProductId { get; set; } public string Barcode { get; set; } = ""; public string ProductName { get; set; } = ""; public decimal Price { get; set; } public int StockQuantity { get; set; } }
    private class CartLine { public int ProductId { get; set; } public string ProductName { get; set; } = ""; public decimal UnitPrice { get; set; } public int Quantity { get; set; } public decimal TotalPrice => UnitPrice * Quantity; }
    public class CheckoutResult { public int Id { get; set; } public decimal Total { get; set; } public decimal Change { get; set; } public int RewardPointsAwarded { get; set; } }
}
