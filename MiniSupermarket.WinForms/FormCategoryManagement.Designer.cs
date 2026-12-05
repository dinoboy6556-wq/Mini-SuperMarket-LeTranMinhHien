namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            label1 = new Label(); txtKeyword = new TextBox(); btnSearch = new Button();
            label2 = new Label(); txtId = new TextBox(); btnLoad = new Button();
            btnAdd = new Button(); btnUpdate = new Button(); btnDelete = new Button();
            dgvCategories = new DataGridView(); txtCategoryName = new TextBox();
            txtDescription = new TextBox(); label3 = new Label(); label4 = new Label();

            var root = new TableLayoutPanel();
            var heading = new Panel(); var title = new Label(); var subtitle = new Label();
            var searchCard = new Panel(); var searchLayout = new TableLayoutPanel();
            var editCard = new Panel(); var editLayout = new TableLayoutPanel();
            var fields = new TableLayoutPanel(); var actions = new FlowLayoutPanel();
            var listCard = new Panel(); var listLayout = new TableLayoutPanel(); var listTitle = new Label();

            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();

            root.Dock = DockStyle.Fill; root.Padding = new Padding(28, 20, 28, 22); root.BackColor = Color.FromArgb(245, 247, 250);
            root.ColumnCount = 1; root.RowCount = 4;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 78)); root.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 190)); root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            heading.Dock = DockStyle.Fill;
            title.Text = "QUẢN LÝ NHÓM HÀNG"; title.Font = new Font("Segoe UI", 21, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(25, 50, 75); title.AutoSize = true; title.Location = new Point(0, 0);
            subtitle.Text = "Danh mục hàng hóa · Thêm, cập nhật và tra cứu nhóm hàng";
            subtitle.Font = new Font("Segoe UI", 9.5F); subtitle.ForeColor = Color.FromArgb(105, 119, 133);
            subtitle.AutoSize = true; subtitle.Location = new Point(2, 43); heading.Controls.AddRange(new Control[] { title, subtitle });

            searchCard.Dock = DockStyle.Fill; searchCard.BackColor = Color.White; searchCard.Padding = new Padding(16, 8, 16, 8);
            searchLayout.Dock = DockStyle.Fill; searchLayout.ColumnCount = 4; searchLayout.RowCount = 2;
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112));
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 18)); searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118));
            searchLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22)); searchLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            label1.Text = "Tìm theo tên nhóm hàng"; label1.AutoSize = true; label1.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(69, 84, 99); label1.Anchor = AnchorStyles.Left;
            txtKeyword.Dock = DockStyle.Fill; txtKeyword.Font = new Font("Segoe UI", 10); txtKeyword.PlaceholderText = "Nhập từ khóa...";
            btnSearch.Text = "Tìm kiếm"; btnSearch.Dock = DockStyle.Fill; StyleButton(btnSearch, Color.FromArgb(37, 99, 235));
            btnLoad.Text = "Tải lại dữ liệu"; btnLoad.Dock = DockStyle.Fill; StyleButton(btnLoad, Color.FromArgb(71, 85, 105));
            searchLayout.Controls.Add(label1, 0, 0); searchLayout.SetColumnSpan(label1, 4);
            searchLayout.Controls.Add(txtKeyword, 0, 1); searchLayout.Controls.Add(btnSearch, 1, 1); searchLayout.Controls.Add(btnLoad, 3, 1);
            searchCard.Controls.Add(searchLayout);

            editCard.Dock = DockStyle.Fill; editCard.BackColor = Color.White; editCard.Padding = new Padding(16, 8, 16, 8);
            editLayout.Dock = DockStyle.Fill; editLayout.ColumnCount = 2; editLayout.RowCount = 2;
            editLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62)); editLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            editLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 27)); editLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var formTitle = new Label { Text = "Thông tin nhóm hàng", AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(25, 50, 75), Anchor = AnchorStyles.Left };
            fields.Dock = DockStyle.Fill; fields.ColumnCount = 2; fields.RowCount = 3;
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150)); fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 3; i++) fields.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            ConfigureField(label2, "Mã nhóm hàng"); ConfigureField(label3, "Tên nhóm hàng"); ConfigureField(label4, "Mô tả");
            txtId.ReadOnly = true; txtId.BackColor = Color.FromArgb(244, 246, 248);
            foreach (var box in new[] { txtId, txtCategoryName, txtDescription })
            {
                box.Dock = DockStyle.Fill; box.Font = new Font("Segoe UI", 9.5F); box.Margin = new Padding(0, 4, 8, 4);
            }
            fields.Controls.Add(label2, 0, 0); fields.Controls.Add(txtId, 1, 0);
            fields.Controls.Add(label3, 0, 1); fields.Controls.Add(txtCategoryName, 1, 1);
            fields.Controls.Add(label4, 0, 2); fields.Controls.Add(txtDescription, 1, 2);
            actions.Dock = DockStyle.Fill; actions.Padding = new Padding(14, 8, 0, 0); actions.WrapContents = true;
            actions.FlowDirection = FlowDirection.LeftToRight;
            btnAdd.Text = "Thêm mới"; btnUpdate.Text = "Sửa"; btnDelete.Text = "Xóa";
            foreach (var button in new[] { btnAdd, btnUpdate, btnDelete })
            {
                button.Size = new Size(105, 36); button.Margin = new Padding(0, 0, 8, 8);
            }
            StyleButton(btnAdd, Color.FromArgb(22, 163, 74)); StyleButton(btnUpdate, Color.FromArgb(37, 99, 235));
            StyleButton(btnDelete, Color.FromArgb(220, 53, 69)); actions.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete });
            editLayout.Controls.Add(formTitle, 0, 0); editLayout.SetColumnSpan(formTitle, 2);
            editLayout.Controls.Add(fields, 0, 1); editLayout.Controls.Add(actions, 1, 1); editCard.Controls.Add(editLayout);

            listCard.Dock = DockStyle.Fill; listCard.BackColor = Color.White; listCard.Padding = new Padding(16, 8, 16, 12);
            listLayout.Dock = DockStyle.Fill; listLayout.ColumnCount = 1; listLayout.RowCount = 2;
            listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28)); listLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            listTitle.Text = "Danh sách nhóm hàng"; listTitle.AutoSize = true; listTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            listTitle.ForeColor = Color.FromArgb(25, 50, 75); listTitle.Anchor = AnchorStyles.Left;
            dgvCategories.Dock = DockStyle.Fill; dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.ReadOnly = true; dgvCategories.AllowUserToAddRows = false; dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.MultiSelect = false; dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvCategories.RowHeadersVisible = false;
            dgvCategories.BackgroundColor = Color.White; dgvCategories.BorderStyle = BorderStyle.None; dgvCategories.GridColor = Color.FromArgb(232, 237, 242);
            dgvCategories.EnableHeadersVisualStyles = false; dgvCategories.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(239, 244, 249);
            dgvCategories.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(50, 67, 84); dgvCategories.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvCategories.ColumnHeadersHeight = 38; dgvCategories.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvCategories.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254); dgvCategories.DefaultCellStyle.SelectionForeColor = Color.FromArgb(25, 50, 75);
            dgvCategories.RowTemplate.Height = 34;
            listLayout.Controls.Add(listTitle, 0, 0); listLayout.Controls.Add(dgvCategories, 0, 1); listCard.Controls.Add(listLayout);

            root.Controls.Add(heading, 0, 0); root.Controls.Add(searchCard, 0, 1); root.Controls.Add(editCard, 0, 2); root.Controls.Add(listCard, 0, 3);
            Controls.Add(root); ClientSize = new Size(1040, 700); MinimumSize = new Size(820, 600);
            StartPosition = FormStartPosition.CenterScreen; BackColor = Color.FromArgb(245, 247, 250);
            Name = "FormCategoryManagement"; Text = "Quản lý nhóm hàng - MiniSupermarket"; Font = new Font("Segoe UI", 9F);
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit(); ResumeLayout(false);
        }

        private static void ConfigureField(Label label, string text)
        {
            label.Text = text; label.AutoSize = true; label.Anchor = AnchorStyles.Left;
            label.Font = new Font("Segoe UI", 9, FontStyle.Bold); label.ForeColor = Color.FromArgb(69, 84, 99);
            label.Margin = new Padding(0, 8, 0, 0);
        }

        private static void StyleButton(Button button, Color backColor, Color? foreColor = null)
        {
            button.FlatStyle = FlatStyle.Flat; button.FlatAppearance.BorderSize = 0; button.BackColor = backColor;
            button.ForeColor = foreColor ?? Color.White; button.Font = new Font("Segoe UI", 9, FontStyle.Bold); button.Cursor = Cursors.Hand;
        }

        private Label label1, label2, label3, label4;
        private TextBox txtKeyword, txtId, txtCategoryName, txtDescription;
        private Button btnSearch, btnLoad, btnAdd, btnUpdate, btnDelete;
        private DataGridView dgvCategories;
    }
}
