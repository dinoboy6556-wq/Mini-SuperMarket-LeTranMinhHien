namespace MiniSupermarket.WinForms;

public sealed class FormUserManagement : Form
{
    private readonly DataGridView grid = WorkspaceUi.Grid();
    private readonly TextBox username = new(), fullName = new(), password = new() { UseSystemPasswordChar = true };
    private readonly ComboBox role = new() { DropDownStyle = ComboBoxStyle.DropDownList };

    public FormUserManagement()
    {
        role.Items.AddRange(["Admin", "Cashier", "Warehouse"]); role.SelectedIndex = 1;
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(8) };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60)); root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        var editor = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White };
        var fields = WorkspaceUi.Fields();
        WorkspaceUi.Field(fields, "Tài khoản", username); WorkspaceUi.Field(fields, "Họ tên", fullName);
        WorkspaceUi.Field(fields, "Mật khẩu", password); WorkspaceUi.Field(fields, "Vai trò", role);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
        actions.Controls.AddRange([WorkspaceUi.Button("Tạo tài khoản", CreateAsync), WorkspaceUi.Button("Đặt lại mật khẩu", ResetAsync),
            WorkspaceUi.Button("Khóa / mở khóa", ToggleAsync), WorkspaceUi.Button("Tải lại", LoadAsync)]);
        editor.Controls.Add(actions); editor.Controls.Add(fields); fields.BringToFront();
        root.Controls.Add(grid, 0, 0); root.Controls.Add(editor, 1, 0); Controls.Add(root);
        grid.CellClick += (_, e) => { if (e.RowIndex >= 0 && grid.Rows[e.RowIndex].DataBoundItem is StaffRow u) { username.Text = u.Username; fullName.Text = u.FullName; role.SelectedItem = u.Role; password.Clear(); } };
        Load += async (_, _) => await WorkspaceUi.RunAsync(LoadAsync);
    }

    private Task LoadAsync() => WorkspaceUi.RunAsync(async () => { grid.DataSource = await WorkspaceUi.GetAsync<List<StaffRow>>("users"); });
    private int SelectedId() => (grid.CurrentRow?.DataBoundItem as StaffRow)?.Id ?? throw new Exception("Chọn tài khoản trong danh sách.");
    private async Task CreateAsync()
    {
        await WorkspaceUi.SendAsync<bool>(HttpMethod.Post, "users", new { Username = username.Text.Trim(), FullName = fullName.Text.Trim(), Password = password.Text, Role = role.SelectedItem?.ToString() });
        username.Clear(); fullName.Clear(); password.Clear(); await LoadAsync();
    }
    private async Task ResetAsync()
    {
        int id = SelectedId();
        if (password.Text.Length < 6) throw new Exception("Nhập mật khẩu mới từ 6 ký tự.");
        await WorkspaceUi.SendAsync<bool>(HttpMethod.Post, $"users/{id}/reset-password", new { Password = password.Text });
        password.Clear(); MessageBox.Show("Đã đặt lại mật khẩu.");
    }
    private async Task ToggleAsync()
    {
        int id = SelectedId();
        if (MessageBox.Show("Thay đổi trạng thái tài khoản đã chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        await WorkspaceUi.SendAsync<bool>(HttpMethod.Post, $"users/{id}/toggle-lock"); await LoadAsync();
    }
    public class StaffRow { public int Id { get; set; } public string Username { get; set; } = ""; public string FullName { get; set; } = ""; public string Role { get; set; } = ""; public bool IsActive { get; set; } }
}
