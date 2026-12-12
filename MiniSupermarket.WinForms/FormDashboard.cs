namespace MiniSupermarket.WinForms;

public sealed class FormDashboard : Form
{
    public FormDashboard()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        var root = new TableLayoutPanel();
        var heading = new TableLayoutPanel();
        var title = new Label();
        var role = new Label();
        var subtitle = new Label();
        var cards = new TableLayoutPanel();

        SuspendLayout();
        Text = "Trang chính - MiniSupermarket";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(760, 520);
        ClientSize = new Size(920, 600);
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 10F);

        root.Dock = DockStyle.Fill;
        root.Padding = new Padding(32, 26, 32, 30);
        root.ColumnCount = 1;
        root.RowCount = 3;
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        heading.Dock = DockStyle.Fill;
        heading.ColumnCount = 2;
        heading.RowCount = 1;
        heading.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        heading.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        title.Text = "MINI SUPERMARKET";
        title.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(25, 50, 75);
        title.Dock = DockStyle.Fill;
        title.TextAlign = ContentAlignment.MiddleLeft;
        role.Text = $"Đang đăng nhập: {SessionManager.CurrentRole}";
        role.AutoSize = true;
        role.Padding = new Padding(12, 8, 12, 8);
        role.Margin = new Padding(8, 12, 0, 12);
        role.BackColor = Color.FromArgb(219, 234, 254);
        role.ForeColor = Color.FromArgb(29, 78, 216);
        role.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        role.TextAlign = ContentAlignment.MiddleCenter;
        heading.Controls.Add(title, 0, 0);
        heading.Controls.Add(role, 1, 0);

        subtitle.Text = "Chọn màn hình quản lý bạn muốn mở.";
        subtitle.Dock = DockStyle.Fill;
        subtitle.Font = new Font("Segoe UI", 11F);
        subtitle.ForeColor = Color.FromArgb(105, 119, 133);
        subtitle.TextAlign = ContentAlignment.MiddleLeft;

        cards.Dock = DockStyle.Fill;
        cards.ColumnCount = 2;
        cards.RowCount = 1;
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        var categoryCard = CreateCard(
            "Quản lý nhóm hàng",
            "Thêm, chỉnh sửa, xóa và tìm kiếm các nhóm hàng của siêu thị.",
            "Mở quản lý nhóm hàng",
            Color.FromArgb(37, 99, 235));
        var customerCard = CreateCard(
            "Quản lý khách hàng",
            "Tra cứu khách hàng, cập nhật thông tin và quản lý điểm thành viên.",
            "Mở quản lý khách hàng",
            Color.FromArgb(22, 163, 74));

        categoryCard.Button.Click += (_, _) =>
        {
            using var form = new FormCategoryManagement();
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog(this);
        };
        customerCard.Button.Click += (_, _) =>
        {
            using var form = new FormCustomerManagement();
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog(this);
        };

        cards.Controls.Add(categoryCard.Panel, 0, 0);
        cards.Controls.Add(customerCard.Panel, 1, 0);
        root.Controls.Add(heading, 0, 0);
        root.Controls.Add(subtitle, 0, 1);
        root.Controls.Add(cards, 0, 2);
        Controls.Add(root);
        ResumeLayout(false);
    }

    private static (Panel Panel, Button Button) CreateCard(string title, string description, string buttonText, Color accent)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(22),
            Margin = new Padding(0, 0, 14, 0)
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = Padding.Empty
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

        var titleLabel = new Label
        {
            Text = title,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 50, 75),
            TextAlign = ContentAlignment.MiddleLeft
        };
        var descriptionLabel = new Label
        {
            Text = description,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.FromArgb(85, 100, 115),
            Padding = new Padding(0, 8, 0, 0)
        };
        var button = new Button
        {
            Text = buttonText,
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            BackColor = accent,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;

        layout.Controls.Add(titleLabel, 0, 0);
        layout.Controls.Add(descriptionLabel, 0, 1);
        layout.Controls.Add(button, 0, 2);
        panel.Controls.Add(layout);
        return (panel, button);
    }
}
