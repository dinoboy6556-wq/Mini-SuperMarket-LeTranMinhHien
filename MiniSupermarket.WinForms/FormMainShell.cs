namespace MiniSupermarket.WinForms;

public sealed class FormMainShell : Form
{
    private readonly Panel panelMainContent = new() { Dock = DockStyle.Fill, Padding = new Padding(16), BackColor = WorkspaceUi.Canvas };
    private readonly Label lblTitle = new() { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = WorkspaceUi.Ink, TextAlign = ContentAlignment.MiddleLeft };
    private readonly Dictionary<string, string> subtitles = new()
    {
        ["pos"] = "Bán hàng và thanh toán tại quầy",
        ["category"] = "Quản lý danh mục sản phẩm của cửa hàng",
        ["product"] = "Theo dõi giá bán và tồn kho",
        ["customer"] = "Thông tin và thành viên",
        ["orders"] = "Tra cứu hóa đơn và từng sản phẩm đã bán",
        ["report"] = "Theo dõi kết quả bán hàng",
        ["users"] = "Quản lý quyền truy cập"
    };
    private readonly Label lblSubtitle = new() { Dock = DockStyle.Fill, ForeColor = WorkspaceUi.Muted, Font = new Font("Segoe UI", 9) };
    private readonly Dictionary<string, Button> buttons = new();
    private readonly Dictionary<string, (string Title, Func<Form> Create, string[] Roles)> pages = new()
    {
        ["pos"] = ("Quầy bán hàng POS", () => new FormPOS(), ["Admin", "Cashier"]),
        ["category"] = ("Quản lý nhóm hàng", () => new FormCategoryManagement(), ["Admin", "Warehouse"]),
        ["product"] = ("Sản phẩm và kho hàng", () => new FormProductManagement(), ["Admin", "Warehouse"]),
        ["customer"] = ("Khách hàng thành viên", () => new FormCustomerManagement(), ["Admin", "Cashier"]),
        ["orders"] = ("Lịch sử đơn hàng", () => new FormOrderHistory(), ["Admin", "Cashier"]),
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
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var sidebar = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = WorkspaceUi.Forest, ColumnCount = 1, RowCount = 4, Padding = new Padding(14) };
        sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 85));
        sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        sidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        var brand = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
        brand.Controls.Add(new Label { Text = "Bán lẻ & kho hàng", Dock = DockStyle.Bottom, Height = 26,
            ForeColor = Color.FromArgb(170, 206, 183), Font = new Font("Segoe UI", 9), TextAlign = ContentAlignment.MiddleLeft });
        brand.Controls.Add(new Label { Text = "NUTRI MART", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(224, 245, 230),
            Font = new Font("Segoe UI", 13, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft });
        sidebar.Controls.Add(brand, 0, 0);
        var menu = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
        foreach (var (key, caption) in new[] { ("pos", "Bán hàng (POS)"), ("orders", "Lịch sử đơn hàng"), ("category", "Nhóm hàng"), ("product", "Sản phẩm và kho"), ("customer", "Khách hàng"), ("report", "Báo cáo doanh thu"), ("users", "Tài khoản") })
        {
            var button = new Button { Text = caption, Tag = key, Size = new Size(208, 46), Margin = new Padding(0, 4, 0, 4), FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(229, 242, 234), BackColor = WorkspaceUi.Forest, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0), Cursor = Cursors.Hand, Visible = CanOpen(key), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = WorkspaceUi.PrimaryHover;
            button.Click += (_, _) => OpenPage(key);
            buttons[key] = button;
            menu.Controls.Add(button);
        }
        void FitMenuButtons()
        {
            int width = Math.Max(100, menu.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 4);
            foreach (Button button in buttons.Values) button.Width = width;
        }
        menu.SizeChanged += (_, _) => FitMenuButtons();
        FitMenuButtons();
        sidebar.Controls.Add(new Label { Text = "CHỨC NĂNG", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(157, 198, 174),
            Font = new Font("Segoe UI", 8, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
        sidebar.Controls.Add(menu, 0, 2);
        var logout = new Button { Text = "Đăng xuất", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(38, 82, 64), ForeColor = Color.White, Cursor = Cursors.Hand };
        logout.FlatAppearance.BorderSize = 0;
        logout.Click += (_, _) => { if (MessageBox.Show("Bạn muốn đăng xuất?", "Đăng xuất", MessageBoxButtons.YesNo) == DialogResult.Yes) { DialogResult = DialogResult.Retry; Close(); } };
        sidebar.Controls.Add(logout, 0, 3);
        var workspace = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        workspace.RowStyles.Add(new RowStyle(SizeType.Absolute, 108));
        workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var header = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(22, 12, 18, 12), Margin = Padding.Empty };
        var heading = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 5, 10, 5) };
        lblTitle.AutoEllipsis = true;
        lblSubtitle.AutoEllipsis = true;
        lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Height = 38;
        lblSubtitle.Dock = DockStyle.Fill;
        heading.Controls.Add(lblSubtitle);
        heading.Controls.Add(lblTitle);
        header.Controls.Add(heading);
        var accountCard = CreateAccountCard();
        accountCard.Dock = DockStyle.Right;
        accountCard.Width = 232;
        header.Controls.Add(accountCard);
        workspace.Controls.Add(header, 0, 0);
        workspace.Controls.Add(panelMainContent, 0, 1);
        root.Controls.Add(sidebar, 0, 0);
        root.Controls.Add(workspace, 1, 0);
        Controls.Add(root);
        Shown += (_, _) => OpenPage(SessionManager.CurrentRole switch { "Cashier" => "pos", "Warehouse" => "product", _ => "category" });
    }

    private bool CanOpen(string key) => pages.TryGetValue(key, out var page) && page.Roles.Contains(SessionManager.CurrentRole);

    private static Control CreateAccountCard()
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = WorkspaceUi.Soft, Padding = new Padding(8, 4, 8, 4), Margin = Padding.Empty
        };
        var avatar = new Panel { Dock = DockStyle.Left, Width = 44, Margin = Padding.Empty };
        string initials = string.Concat(SessionManager.CurrentFullName
            .Split(' ', StringSplitOptions.RemoveEmptyEntries).TakeLast(2)
            .Select(part => char.ToUpperInvariant(part[0])));
        avatar.Paint += (_, e) =>
        {
            int diameter = Math.Min(36, Math.Min(avatar.ClientSize.Width, avatar.ClientSize.Height));
            if (diameter <= 0) return;
            var bounds = new Rectangle((avatar.ClientSize.Width - diameter) / 2,
                (avatar.ClientSize.Height - diameter) / 2, diameter, diameter);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(WorkspaceUi.Primary);
            e.Graphics.FillEllipse(brush, bounds);
            TextRenderer.DrawText(e.Graphics, initials, avatar.Font, bounds, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        };
        var details = new Panel
        {
            Dock = DockStyle.Fill, Padding = new Padding(2, 5, 0, 5), Margin = Padding.Empty
        };
        var name = new Label
        {
            Text = SessionManager.CurrentFullName, Dock = DockStyle.Top, Height = 25, AutoEllipsis = true,
            ForeColor = WorkspaceUi.Forest, Font = new Font("Segoe UI", 10, FontStyle.Bold),
            TextAlign = ContentAlignment.BottomLeft, Margin = Padding.Empty
        };
        var role = new Label
        {
            Text = SessionManager.CurrentRole switch
            {
                "Admin" => "Quản trị viên",
                "Cashier" => "Thu ngân",
                "Warehouse" => "Nhân viên kho",
                _ => SessionManager.CurrentRole
            },
            Dock = DockStyle.Fill, AutoEllipsis = true, ForeColor = WorkspaceUi.Muted,
            Font = new Font("Segoe UI", 9), TextAlign = ContentAlignment.TopLeft, Margin = Padding.Empty
        };
        details.Controls.Add(role);
        details.Controls.Add(name);
        card.Controls.Add(details);
        card.Controls.Add(avatar);
        var tip = new ToolTip();
        tip.SetToolTip(name, SessionManager.CurrentFullName);
        card.Disposed += (_, _) => tip.Dispose();
        return card;
    }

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
        lblSubtitle.Text = subtitles[key];
        foreach (var (name, button) in buttons)
            button.BackColor = name == key ? WorkspaceUi.Primary : WorkspaceUi.Forest;
    }
}
