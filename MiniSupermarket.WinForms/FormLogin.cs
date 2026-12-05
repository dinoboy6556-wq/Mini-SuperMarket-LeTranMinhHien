namespace MiniSupermarket.WinForms;

public sealed class FormLogin : Form
{
    private readonly TextBox txtUser = new();
    private readonly TextBox txtPass = new();
    private readonly Button btnLogin = new();
    private FormCustomerManagement? _customerForm;
    private FormCategoryManagement? _categoryForm;
    private bool _closingManagementForms;

    public FormLogin()
    {
        InitializeComponent();
        btnLogin.Click += btnLogin_Click;
        AcceptButton = btnLogin;
    }

    private void ShowManagementForms()
    {
        var area = Screen.FromControl(this).WorkingArea;
        _customerForm = new FormCustomerManagement { StartPosition = FormStartPosition.Manual };
        _categoryForm = new FormCategoryManagement { StartPosition = FormStartPosition.Manual };

        _categoryForm.Location = new Point(area.Left + 20, area.Top + 35);
        _customerForm.Location = new Point(
            Math.Max(area.Left + 20, area.Right - _customerForm.Width - 20), area.Top + 75);

        _customerForm.FormClosed += ManagementForm_FormClosed;
        _categoryForm.FormClosed += ManagementForm_FormClosed;
        Hide();
        _customerForm.Show();
        _categoryForm.Show();
    }

    private void ManagementForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        if (_closingManagementForms) return;
        _closingManagementForms = true;

        if (_customerForm is { IsDisposed: false }) _customerForm.Close();
        if (_categoryForm is { IsDisposed: false }) _categoryForm.Close();

        SessionManager.Clear();
        Close();
    }

    private void InitializeComponent()
    {
        var layout = new TableLayoutPanel();
        var title = new Label();
        var subtitle = new Label();
        var lblUser = new Label();
        var lblPass = new Label();

        SuspendLayout();
        Text = "Đăng nhập - MiniSupermarket";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(440, 340);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 10F);

        layout.Dock = DockStyle.Fill;
        layout.Padding = new Padding(34, 26, 34, 28);
        layout.ColumnCount = 1;
        layout.RowCount = 7;
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        title.Text = "MINI SUPERMARKET";
        title.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(25, 50, 75);
        title.Dock = DockStyle.Fill;
        subtitle.Text = "Đăng nhập để tiếp tục";
        subtitle.ForeColor = Color.FromArgb(105, 119, 133);
        subtitle.Dock = DockStyle.Fill;
        lblUser.Text = "Tài khoản";
        lblUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblUser.Dock = DockStyle.Fill;
        txtUser.Dock = DockStyle.Fill;
        txtUser.PlaceholderText = "Nhập tài khoản";
        lblPass.Text = "Mật khẩu";
        lblPass.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPass.Dock = DockStyle.Fill;
        txtPass.Dock = DockStyle.Fill;
        txtPass.PlaceholderText = "Nhập mật khẩu";
        txtPass.UseSystemPasswordChar = true;
        btnLogin.Text = "Đăng nhập hệ thống";
        btnLogin.Dock = DockStyle.Fill;
        btnLogin.Height = 42;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.BackColor = Color.FromArgb(37, 99, 235);
        btnLogin.ForeColor = Color.White;
        btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLogin.Cursor = Cursors.Hand;

        layout.Controls.Add(title, 0, 0);
        layout.Controls.Add(subtitle, 0, 1);
        layout.Controls.Add(lblUser, 0, 2);
        layout.Controls.Add(txtUser, 0, 3);
        layout.Controls.Add(lblPass, 0, 4);
        layout.Controls.Add(txtPass, 0, 5);
        layout.Controls.Add(btnLogin, 0, 6);

        Controls.Add(layout);
        ResumeLayout(false);
    }

    private async void btnLogin_Click(object? sender, EventArgs e)
    {
        var username = txtUser.Text.Trim();
        var password = txtPass.Text;
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu.", "Thiếu thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnLogin.Enabled = false;
        btnLogin.Text = "Đang đăng nhập...";
        try
        {
            if (!await ApiClientService.LoginAsync(username, password))
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu.", "Đăng nhập thất bại",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Đăng nhập thành công với quyền {SessionManager.CurrentRole}.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            ShowManagementForms();
        }
        catch (HttpRequestException ex)
        {
            MessageBox.Show($"Không kết nối được API tại {ApiClientService.ApiBaseAddress}\n{ex.Message}",
                "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không thể đăng nhập: " + ex.Message, "Lỗi hệ thống",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed)
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Đăng nhập hệ thống";
            }
        }
    }
}
