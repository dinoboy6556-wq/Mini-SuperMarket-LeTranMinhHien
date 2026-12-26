using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms;

internal static class WorkspaceUi
{
    public static readonly Color Forest = Color.FromArgb(20, 62, 49);
    public static readonly Color Primary = Color.FromArgb(22, 112, 78);
    public static readonly Color PrimaryHover = Color.FromArgb(16, 90, 62);
    public static readonly Color Ink = Color.FromArgb(29, 52, 44);
    public static readonly Color Muted = Color.FromArgb(89, 110, 101);
    public static readonly Color Canvas = Color.FromArgb(241, 246, 243);
    public static readonly Color Line = Color.FromArgb(222, 233, 226);
    public static readonly Color Soft = Color.FromArgb(228, 240, 232);
    public static readonly Color Danger = Color.FromArgb(177, 55, 54);

    public static void StyleButton(Button button, Color? color = null)
    {
        var text = button.Text.ToLowerInvariant();
        var secondary = text.Contains("tải") || text.Contains("làm mới") || text.Contains("bỏ ") || text.Contains("đặt lại");
        var danger = text.Contains("xóa") || text.Contains("khóa");
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = color ?? (danger ? Danger : secondary ? Soft : Primary);
        button.ForeColor = secondary && color is null ? Forest : Color.White;
        button.FlatAppearance.MouseOverBackColor = secondary && color is null ? Line : danger ? Color.FromArgb(148, 43, 43) : PrimaryHover;
        button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
        button.UseVisualStyleBackColor = false;
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.EnableHeadersVisualStyles = false;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.GridColor = Line;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Soft;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Forest;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grid.ColumnHeadersHeight = 38;
        grid.DefaultCellStyle.BackColor = Color.White;
        grid.DefaultCellStyle.ForeColor = Ink;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 231, 215);
        grid.DefaultCellStyle.SelectionForeColor = Forest;
        grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 248);
        grid.RowTemplate.Height = 34;
    }
    public static async Task<T> GetAsync<T>(string path)
    {
        using var client = ApiClientService.CreateAuthenticatedClient();
        using var response = await client.GetAsync(path);
        await EnsureAsync(response);
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }

    public static async Task<T> SendAsync<T>(HttpMethod method, string path, object? body = null)
    {
        using var client = ApiClientService.CreateAuthenticatedClient();
        using var request = new HttpRequestMessage(method, path);
        if (body is not null) request.Content = JsonContent.Create(body);
        using var response = await client.SendAsync(request);
        await EnsureAsync(response);
        if (typeof(T) == typeof(bool)) return (T)(object)true;
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }

    private static async Task EnsureAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        var content = await response.Content.ReadAsStringAsync();
        try
        {
            using var json = JsonDocument.Parse(content);
            if (json.RootElement.TryGetProperty("message", out var message)) content = message.GetString() ?? content;
            else if (json.RootElement.TryGetProperty("title", out var title)) content = title.GetString() ?? content;
        }
        catch (JsonException) { }
        throw new HttpRequestException($"{(int)response.StatusCode}: {content}");
    }

    public static async Task RunAsync(Func<Task> action)
    {
        try { await action(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Không thể thực hiện", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    public static DataGridView Grid()
    {
        var grid = new DataGridView {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
        MultiSelect = false, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White,
        BorderStyle = BorderStyle.None
        };
        StyleGrid(grid);
        return grid;
    }

    public static Button Button(string text, Func<Task> action)
    {
        var button = new Button { Text = text, AutoSize = true, Height = 36, FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, Margin = new Padding(3) };
        StyleButton(button);
        button.Click += async (_, _) => { button.Enabled = false; try { await RunAsync(action); } finally { if (!button.IsDisposed) button.Enabled = true; } };
        return button;
    }

    public static void Field(TableLayoutPanel panel, string label, Control input)
    {
        int row = panel.RowCount++;
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 39));
        panel.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
        input.Dock = DockStyle.Fill;
        panel.Controls.Add(input, 1, row);
    }

    public static TableLayoutPanel Fields()
    {
        var panel = new TableLayoutPanel { ColumnCount = 2, RowCount = 0, Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        return panel;
    }
}

public class CategoryLookup { public int CategoryId { get; set; } public string CategoryName { get; set; } = ""; }
public class StockProduct
{
    public int ProductId { get; set; }
    public string Barcode { get; set; } = "";
    public string ProductName { get; set; } = "";
    public decimal Price { get; set; }
    public decimal CostPrice { get; set; }
    public int StockQuantity { get; set; }
    public int MinStockQuantity { get; set; }
    public string Unit { get; set; } = "";
    public DateTime? BestBeforeDate { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName => Category?.CategoryName ?? "";
    public CategoryLookup? Category { get; set; }
}
