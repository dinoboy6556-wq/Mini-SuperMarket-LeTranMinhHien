namespace MiniSupermarket.WinForms;

public sealed class FormProductManagement : Form
{
    private readonly DataGridView grid = WorkspaceUi.Grid();
    private readonly TextBox search = new(), id = new() { ReadOnly = true }, barcode = new(), name = new(), unit = new() { Text = "sp" };
    private readonly NumericUpDown price = new() { Maximum = 1000000000000m, ThousandsSeparator = true }, cost = new() { Maximum = 1000000000000m, ThousandsSeparator = true }, stock = new() { Maximum = int.MaxValue }, minimum = new() { Maximum = int.MaxValue, Value = 5 };
    private readonly ComboBox category = new() { DropDownStyle = ComboBoxStyle.DropDownList }, filter = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker expiry = new() { ShowCheckBox = true, Checked = false, Format = DateTimePickerFormat.Short };
    private List<StockProduct> products = new();

    public FormProductManagement()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(8) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var tools = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        search.Width = 180; search.PlaceholderText = "Tên hoặc mã vạch"; filter.Width = 165;
        tools.Controls.AddRange([search, filter, WorkspaceUi.Button("Lọc", () => { Filter(); return Task.CompletedTask; }), WorkspaceUi.Button("Tải lại", LoadAsync)]);
        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60)); body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        var editor = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White };
        var fields = WorkspaceUi.Fields();
        WorkspaceUi.Field(fields, "Mã", id); WorkspaceUi.Field(fields, "Mã vạch", barcode); WorkspaceUi.Field(fields, "Tên hàng", name);
        WorkspaceUi.Field(fields, "Giá bán", price); WorkspaceUi.Field(fields, "Giá vốn", cost); WorkspaceUi.Field(fields, "Tồn kho", stock);
        WorkspaceUi.Field(fields, "Tồn tối thiểu", minimum); WorkspaceUi.Field(fields, "Đơn vị", unit); WorkspaceUi.Field(fields, "Hạn sử dụng", expiry);
        WorkspaceUi.Field(fields, "Nhóm hàng", category);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
        actions.Controls.AddRange([WorkspaceUi.Button("Thêm", () => SaveAsync(false)), WorkspaceUi.Button("Cập nhật", () => SaveAsync(true)), WorkspaceUi.Button("Xóa", DeleteAsync), WorkspaceUi.Button("Làm mới", () => { Clear(); return Task.CompletedTask; })]);
        editor.Controls.Add(actions); editor.Controls.Add(fields); fields.BringToFront();
        body.Controls.Add(grid, 0, 0); body.Controls.Add(editor, 1, 0);
        root.Controls.Add(tools, 0, 0); root.Controls.Add(body, 0, 1); Controls.Add(root);
        grid.CellClick += (_, e) => { if (e.RowIndex >= 0 && grid.Rows[e.RowIndex].DataBoundItem is StockProduct p) Select(p); };
        Load += async (_, _) => await WorkspaceUi.RunAsync(LoadAsync);
    }

    private async Task LoadAsync()
    {
        var categories = await WorkspaceUi.GetAsync<List<CategoryLookup>>("categories");
        category.DataSource = categories; category.DisplayMember = nameof(CategoryLookup.CategoryName); category.ValueMember = nameof(CategoryLookup.CategoryId);
        filter.DataSource = new[] { new CategoryLookup { CategoryName = "Tất cả nhóm" } }.Concat(categories).ToList();
        filter.DisplayMember = nameof(CategoryLookup.CategoryName); filter.ValueMember = nameof(CategoryLookup.CategoryId);
        products = await WorkspaceUi.GetAsync<List<StockProduct>>("products");
        Filter();
    }

    private void Filter()
    {
        var term = search.Text.Trim(); int categoryId = (filter.SelectedItem as CategoryLookup)?.CategoryId ?? 0;
        grid.DataSource = products.Where(p => (categoryId == 0 || p.CategoryId == categoryId) &&
            (p.Barcode.Contains(term, StringComparison.OrdinalIgnoreCase) || p.ProductName.Contains(term, StringComparison.OrdinalIgnoreCase))).ToList();
        if (grid.Columns[nameof(StockProduct.Category)] is { } nested) nested.Visible = false;
    }

    private void Select(StockProduct p)
    {
        id.Text = p.ProductId.ToString(); barcode.Text = p.Barcode; name.Text = p.ProductName; unit.Text = p.Unit;
        price.Value = Math.Clamp(p.Price, price.Minimum, price.Maximum); cost.Value = Math.Clamp(p.CostPrice, cost.Minimum, cost.Maximum);
        stock.Value = p.StockQuantity; minimum.Value = p.MinStockQuantity; category.SelectedValue = p.CategoryId;
        expiry.Checked = p.BestBeforeDate.HasValue; if (p.BestBeforeDate.HasValue) expiry.Value = p.BestBeforeDate.Value;
    }

    private async Task SaveAsync(bool update)
    {
        if (category.SelectedValue is not int categoryId || (update && !int.TryParse(id.Text, out _))) throw new Exception("Chọn nhóm hàng và sản phẩm cần cập nhật.");
        var data = new { Barcode = barcode.Text.Trim(), ProductName = name.Text.Trim(), Price = price.Value, CostPrice = cost.Value,
            StockQuantity = (int)stock.Value, MinStockQuantity = (int)minimum.Value, Unit = unit.Text.Trim(),
            BestBeforeDate = expiry.Checked ? (DateTime?)expiry.Value.Date : null, CategoryId = categoryId };
        await WorkspaceUi.SendAsync<bool>(update ? HttpMethod.Put : HttpMethod.Post, update ? $"products/{id.Text}" : "products", data);
        Clear(); await LoadAsync();
    }

    private async Task DeleteAsync()
    {
        if (string.IsNullOrEmpty(id.Text)) throw new Exception("Chọn sản phẩm cần xóa.");
        if (MessageBox.Show("Xóa sản phẩm đã chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        await WorkspaceUi.SendAsync<bool>(HttpMethod.Delete, $"products/{id.Text}"); Clear(); await LoadAsync();
    }

    private void Clear() { id.Clear(); barcode.Clear(); name.Clear(); price.Value = 0; cost.Value = 0; stock.Value = 0; minimum.Value = 5; unit.Text = "sp"; expiry.Checked = false; }
}
