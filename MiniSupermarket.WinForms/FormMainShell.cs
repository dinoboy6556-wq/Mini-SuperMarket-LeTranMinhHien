namespace MiniSupermarket.WinForms;

public sealed class FormMainShell : Form
{
    private readonly Panel panelMainContent = new() { Dock = DockStyle.Fill, Padding = new Padding(12), BackColor = Color.FromArgb(244, 245, 247) };
    private readonly Label lblTitle = new() { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(25, 50, 75), TextAlign = ContentAlignment.MiddleLeft };
    private readonly Dictionary<string, Button> buttons = new();
    private readonly Dictionary<string, (string Title, Func<Form> Create, string[] Roles)> pages = new()
    {
        ["pos"] = ("Quầy bán hàng POS", () => new FormPOS(), ["Admin", "Cashier"]),
        ["category"] = ("Quản lý nhóm hàng", () => new FormCategoryManagement(), ["Admin", "Warehouse"]),
        ["product"] = ("Sản phẩm và kho hàng", () => new FormProductManagement(), ["Admin", "Warehouse"]),
        ["customer"] = ("Khách hàng thành viên", () => new FormCustomerManagement(), ["Admin", "Cashier"]),
        ["report"] = ("Báo cáo doanh thu", () => new FormQuickReport(), ["Admin"]),
        ["users"] = ("Tài khoản và phân quyền", () => new FormUserManagement(), ["Admin"])
    };
    private Form? currentForm;

    public FormMainShell()
    {
        Text = "Nutri Mart - Bàn làm việc";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1280, 720);
        MinimumSize = new Size(1000, 620);
        Font = new Font("Segoe UI", 10);
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var sidebar = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(24, 30, 48), ColumnCount = 1, RowCount = 3, Padding = new Padding(10) };
        sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
        sidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
        sidebar.Controls.Add(new Label { Text = "NUTRI MART POS", Dock = DockStyle.Fill, ForeColor = Color.White, Font = new Font("Segoe UI", 15, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
        var menu = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
        foreach (var (key, caption) in new[] { ("pos", "Bán hàng (POS)"), ("category", "Nhóm hàng"), ("product", "Sản phẩm và kho"), ("customer", "Khách hàng"), ("report", "Báo cáo doanh thu"), ("users", "Tài khoản") })
        {
            var button = new Button { Text = caption, Tag = key, Size = new Size(204, 44), Margin = new Padding(0, 3, 0, 3), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(38, 47, 68), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0), Cursor = Cursors.Hand, Visible = CanOpen(key) };
            button.FlatAppearance.BorderSize = 0;
            button.Click += (_, _) => OpenPage(key);
            buttons[key] = button;
            menu.Controls.Add(button);
        }
        sidebar.Controls.Add(menu, 0, 1);
        var logout = new Button { Text = "Đăng xuất", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(54, 65, 88), ForeColor = Color.White };
        logout.FlatAppearance.BorderSize = 0;
        logout.Click += (_, _) => { if (MessageBox.Show("Bạn muốn đăng xuất?", "Đăng xuất", MessageBoxButtons.YesNo) == DialogResult.Yes) { DialogResult = DialogResult.Retry; Close(); } };
        sidebar.Controls.Add(logout, 0, 2);
        var workspace = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        workspace.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var header = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16, 0, 16, 0), ColumnCount = 2 };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.Controls.Add(lblTitle, 0, 0);
        header.Controls.Add(new Label { Text = $"{SessionManager.CurrentFullName} · {SessionManager.CurrentRole}", Dock = DockStyle.Fill, AutoSize = true, TextAlign = ContentAlignment.MiddleRight }, 1, 0);
        workspace.Controls.Add(header, 0, 0);
        workspace.Controls.Add(panelMainContent, 0, 1);
        root.Controls.Add(sidebar, 0, 0);
        root.Controls.Add(workspace, 1, 0);
        Controls.Add(root);
        Shown += (_, _) => OpenPage(SessionManager.CurrentRole switch { "Cashier" => "pos", "Warehouse" => "product", _ => "category" });
    }

    private bool CanOpen(string key) => pages.TryGetValue(key, out var page) && page.Roles.Contains(SessionManager.CurrentRole);

    private void OpenPage(string key)
    {
        if (!CanOpen(key))
        {
            MessageBox.Show("Bạn không có quyền mở chức năng này.", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return;
        }
        currentForm?.Dispose();
        panelMainContent.Controls.Clear();
        var page = pages[key];
        currentForm = page.Create();
        currentForm.TopLevel = false;
        currentForm.FormBorderStyle = FormBorderStyle.None;
        currentForm.MinimumSize = Size.Empty;
        currentForm.Dock = DockStyle.Fill;
        panelMainContent.Controls.Add(currentForm);
        currentForm.Show();
        lblTitle.Text = page.Title;
        foreach (var (name, button) in buttons)
            button.BackColor = name == key ? Color.FromArgb(37, 99, 235) : Color.FromArgb(38, 47, 68);
    }
}
