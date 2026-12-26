using System.Drawing.Drawing2D;

namespace MiniSupermarket.WinForms;

public sealed class FormLogin : Form
{
    private readonly TextBox txtUser = new();
    private readonly TextBox txtPass = new();
    private readonly Button btnLogin = new();

    public FormLogin()
    {
        InitializeComponent();
        btnLogin.Click += btnLogin_Click;
        AcceptButton = btnLogin;
    }

    private void InitializeComponent()
    {
        Text = "Đăng nhập - Nutri Mart";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(820, 500);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10F);
        AutoScaleMode = AutoScaleMode.Font;

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        root.Controls.Add(new BrandPanel { Dock = DockStyle.Fill, Margin = Padding.Empty }, 0, 0);

        var form = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 10,
            Padding = new Padding(42, 34, 42, 28), BackColor = Color.White, Margin = Padding.Empty
        };
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 47));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 27));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 27));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        form.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        form.Controls.Add(new Label
        {
            Text = "NUTRI MART  /  NHÂN VIÊN", Dock = DockStyle.Fill,
            ForeColor = WorkspaceUi.Primary, Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        form.Controls.Add(new Label
        {
            Text = "Chào mừng trở lại", Dock = DockStyle.Fill,
            ForeColor = WorkspaceUi.Ink, Font = new Font("Segoe UI", 21F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 1);
        form.Controls.Add(new Label
        {
            Text = "Đăng nhập để truy cập bàn làm việc của bạn.", Dock = DockStyle.Fill,
            ForeColor = WorkspaceUi.Muted, Font = new Font("Segoe UI", 9.5F),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 2);

        form.Controls.Add(FieldLabel("Tài khoản"), 0, 3);
        ConfigureInput(txtUser, "Nhập tên tài khoản");
        form.Controls.Add(txtUser, 0, 4);
        form.Controls.Add(FieldLabel("Mật khẩu"), 0, 5);
        ConfigureInput(txtPass, "Nhập mật khẩu");
        txtPass.UseSystemPasswordChar = true;
        form.Controls.Add(txtPass, 0, 6);
        var showPassword = new CheckBox
        {
            Text = "Hiển thị mật khẩu", Dock = DockStyle.Fill, ForeColor = WorkspaceUi.Muted,
            Cursor = Cursors.Hand, Font = new Font("Segoe UI", 9F)
        };
        showPassword.CheckedChanged += (_, _) => txtPass.UseSystemPasswordChar = !showPassword.Checked;
        form.Controls.Add(showPassword, 0, 7);
        btnLogin.Text = "Đăng nhập hệ thống";
        btnLogin.Dock = DockStyle.Fill;
        btnLogin.Margin = new Padding(0, 3, 0, 3);
        WorkspaceUi.StyleButton(btnLogin);
        form.Controls.Add(btnLogin, 0, 8);
        form.Controls.Add(new Label
        {
            Text = "Hệ thống quản lý cửa hàng Nutri Mart", Dock = DockStyle.Fill,
            ForeColor = WorkspaceUi.Muted, Font = new Font("Segoe UI", 8.5F),
            TextAlign = ContentAlignment.BottomLeft
        }, 0, 9);
        root.Controls.Add(form, 1, 0);
        Controls.Add(root);
        ActiveControl = txtUser;
    }

    private static Label FieldLabel(string text) => new()
    {
        Text = text, Dock = DockStyle.Fill, ForeColor = WorkspaceUi.Ink,
        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft
    };

    private static void ConfigureInput(TextBox input, string placeholder)
    {
        input.Dock = DockStyle.Fill;
        input.Margin = new Padding(0, 5, 0, 5);
        input.BorderStyle = BorderStyle.FixedSingle;
        input.BackColor = WorkspaceUi.Canvas;
        input.ForeColor = WorkspaceUi.Ink;
        input.PlaceholderText = placeholder;
    }

    private void ShowDashboard()
    {
        Hide();
        using var dashboard = new FormMainShell();
        var result = dashboard.ShowDialog();
        SessionManager.Clear();
        if (result == DialogResult.Retry)
        {
            txtUser.Clear();
            txtPass.Clear();
            Show();
            txtUser.Focus();
        }
        else Close();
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
            ShowDashboard();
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

    private sealed class BrandPanel : Panel
    {
        public BrandPanel()
        {
            DoubleBuffered = true;
            BackColor = WorkspaceUi.Forest;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var background = new LinearGradientBrush(ClientRectangle,
                Color.FromArgb(17, 55, 43), Color.FromArgb(29, 103, 69), 55F))
                g.FillRectangle(background, ClientRectangle);

            var state = g.Save();
            g.ScaleTransform(ClientSize.Width / 320F, ClientSize.Height / 500F);
            using var contour = new Pen(Color.FromArgb(55, 173, 223, 163), 1.2F);
            for (int i = 0; i < 9; i++)
            {
                float r = 55 + i * 15;
                g.DrawEllipse(contour, 264 - r, 18 - r * .7F, r * 2, r * 1.4F);
            }
            using var disc = new SolidBrush(Color.FromArgb(37, 225, 244, 203));
            g.FillEllipse(disc, 79, 91, 162, 162);
            using var ring = new Pen(Color.FromArgb(100, 193, 230, 175), 1.5F);
            g.DrawEllipse(ring, 79, 91, 162, 162);
            DrawLeaf(g, 158, 211, -34, 63, Color.FromArgb(157, 209, 129));
            DrawLeaf(g, 161, 204, 31, 76, Color.FromArgb(215, 238, 173));
            using var stem = new Pen(Color.FromArgb(215, 238, 173), 3F) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawBezier(stem, 151, 228, 157, 214, 163, 197, 175, 179);
            using var brandFont = new Font("Segoe UI", 23, FontStyle.Bold);
            using var smallFont = new Font("Segoe UI", 10);
            using var white = new SolidBrush(Color.FromArgb(242, 250, 235));
            using var light = new SolidBrush(Color.FromArgb(195, 222, 201));
            g.DrawString("NUTRI MART", brandFont, white, 31, 290);
            g.DrawString("Thực phẩm xanh", smallFont, light, 34, 337);
            g.DrawString("Quản lý cửa hàng", smallFont, light, 34, 361);
            using var divider = new Pen(Color.FromArgb(90, 193, 230, 175));
            g.DrawLine(divider, 34, 423, 286, 423);
            g.DrawString("HỆ THỐNG BÁN LẺ", smallFont, light, 34, 440);
            g.Restore(state);
        }

        private static void DrawLeaf(Graphics g, float x, float y, float angle, float length, Color color)
        {
            var state = g.Save();
            g.TranslateTransform(x, y);
            g.RotateTransform(angle);
            using var shape = new GraphicsPath();
            shape.AddBezier(0, 0, -length * .38F, -length * .35F, -length * .24F, -length * .78F, 0, -length);
            shape.AddBezier(0, -length, length * .33F, -length * .68F, length * .38F, -length * .28F, 0, 0);
            using var fill = new SolidBrush(color);
            g.FillPath(fill, shape);
            using var vein = new Pen(Color.FromArgb(130, 43, 104, 66), 1.5F);
            g.DrawLine(vein, 0, -3, 0, -length * .84F);
            g.Restore(state);
        }
    }
}
