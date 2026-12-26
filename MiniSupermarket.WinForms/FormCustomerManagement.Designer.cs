#nullable disable
namespace MiniSupermarket.WinForms;

partial class FormCustomerManagement
{
    private Label lblKeyword, lblCustomerId, lblCustomerName, lblPhoneNumber, lblAddress, lblRewardPoints, lblMembershipRank;
    private TextBox txtKeyword, txtCustomerId, txtCustomerName, txtPhoneNumber, txtAddress, txtRewardPoints;
    private ComboBox cboMembershipRank;
    private Button btnSearch, btnLoad, btnAdd, btnUpdate, btnDelete;
    private DataGridView dgvCustomers;

    private void InitializeComponent()
    {
        lblKeyword = new Label(); lblCustomerId = new Label(); lblCustomerName = new Label();
        lblPhoneNumber = new Label(); lblAddress = new Label(); lblRewardPoints = new Label(); lblMembershipRank = new Label();
        txtKeyword = new TextBox { PlaceholderText = "Tên hoặc số điện thoại" };
        txtCustomerId = new TextBox { ReadOnly = true, BackColor = WorkspaceUi.Canvas };
        txtCustomerName = new TextBox(); txtPhoneNumber = new TextBox();
        txtAddress = new TextBox { PlaceholderText = "Số nhà, đường, phường/xã, tỉnh/thành", MaxLength = 200 };
        txtRewardPoints = new TextBox { Text = "0" };
        cboMembershipRank = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        cboMembershipRank.Items.AddRange(["Chuẩn", "Bạc", "Vàng", "Bạch Kim"]);
        cboMembershipRank.SelectedIndex = 0;
        btnSearch = new Button { Text = "Tìm kiếm" }; btnLoad = new Button { Text = "Tải lại dữ liệu" };
        btnAdd = new Button { Text = "Thêm mới" }; btnUpdate = new Button { Text = "Cập nhật" }; btnDelete = new Button { Text = "Xóa" };
        foreach (var button in new[] { btnSearch, btnLoad, btnAdd, btnUpdate, btnDelete })
        {
            WorkspaceUi.StyleButton(button);
            button.AutoSize = true; button.MinimumSize = new Size(96, 34);
        }
        btnSearch.Click += btnSearch_Click; btnLoad.Click += btnLoad_Click;
        btnAdd.Click += btnAdd_Click; btnUpdate.Click += btnUpdate_Click; btnDelete.Click += btnDelete_Click;
        dgvCustomers = WorkspaceUi.Grid();
        dgvCustomers.CellClick += dgvCustomers_CellClick;
        dgvCustomers.DataBindingComplete += (_, _) =>
        {
            foreach (var (property, caption, weight) in new[]
            {
                ("CustomerId", "Mã", 55), ("CustomerName", "Tên khách hàng", 140),
                ("PhoneNumber", "Số điện thoại", 100), ("Address", "Địa chỉ", 240),
                ("RewardPoints", "Điểm", 60), ("MembershipRank", "Hạng", 80)
            })
                if (dgvCustomers.Columns[property] is { } column) { column.HeaderText = caption; column.FillWeight = weight; }
        };

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = WorkspaceUi.Canvas, Padding = new Padding(8) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 220));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var searchCard = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, ColumnCount = 3, RowCount = 2, Padding = new Padding(12, 4, 12, 4) };
        searchCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        searchCard.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        searchCard.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        searchCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        searchCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        ConfigureLabel(lblKeyword, "Tìm khách hàng");
        searchCard.Controls.Add(lblKeyword, 0, 0);
        txtKeyword.Dock = DockStyle.Fill; txtKeyword.Margin = new Padding(0, 4, 8, 4);
        searchCard.Controls.Add(txtKeyword, 0, 1); searchCard.Controls.Add(btnSearch, 1, 1); searchCard.Controls.Add(btnLoad, 2, 1);

        var editCard = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, ColumnCount = 2, RowCount = 3, Padding = new Padding(12, 6, 12, 6) };
        editCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); editCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 28)); editCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        editCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        var title = new Label { Text = "Thông tin khách hàng", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = WorkspaceUi.Forest };
        editCard.Controls.Add(title, 0, 0); editCard.SetColumnSpan(title, 2);
        var left = MakeFields(); var right = MakeFields();
        AddField(left, lblCustomerId, "Mã khách hàng", txtCustomerId, 0);
        AddField(left, lblCustomerName, "Tên khách hàng", txtCustomerName, 1);
        AddField(left, lblPhoneNumber, "Số điện thoại", txtPhoneNumber, 2);
        AddField(right, lblAddress, "Địa chỉ", txtAddress, 0);
        AddField(right, lblRewardPoints, "Điểm tích lũy", txtRewardPoints, 1);
        AddField(right, lblMembershipRank, "Hạng thành viên", cboMembershipRank, 2);
        editCard.Controls.Add(left, 0, 1); editCard.Controls.Add(right, 1, 1);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        actions.Controls.AddRange([btnAdd, btnUpdate, btnDelete]);
        editCard.Controls.Add(actions, 0, 2); editCard.SetColumnSpan(actions, 2);

        var list = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, ColumnCount = 1, RowCount = 2, Padding = new Padding(12, 6, 12, 12) };
        list.RowStyles.Add(new RowStyle(SizeType.Absolute, 30)); list.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        list.Controls.Add(new Label { Text = "Danh sách khách hàng", Dock = DockStyle.Fill, ForeColor = WorkspaceUi.Forest, Font = new Font("Segoe UI", 11, FontStyle.Bold) }, 0, 0);
        list.Controls.Add(dgvCustomers, 0, 1);
        root.Controls.Add(searchCard, 0, 0); root.Controls.Add(editCard, 0, 1); root.Controls.Add(list, 0, 2);
        Controls.Add(root); Text = "Quản lý khách hàng - Nutri Mart"; BackColor = WorkspaceUi.Canvas;
        Load += FormCustomerManagement_Load;
    }

    private static TableLayoutPanel MakeFields()
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, Padding = new Padding(0, 0, 12, 0) };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115)); panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 3; i++) panel.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
        return panel;
    }

    private static void ConfigureLabel(Label label, string text)
    {
        label.Text = text; label.Dock = DockStyle.Fill; label.ForeColor = WorkspaceUi.Muted;
        label.TextAlign = ContentAlignment.MiddleLeft; label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
    }

    private static void AddField(TableLayoutPanel panel, Label label, string text, Control input, int row)
    {
        ConfigureLabel(label, text); input.Dock = DockStyle.Fill; input.Margin = new Padding(2, 4, 4, 4);
        panel.Controls.Add(label, 0, row); panel.Controls.Add(input, 1, row);
    }
}
