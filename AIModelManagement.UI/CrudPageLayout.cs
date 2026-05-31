namespace AIModelManagement.UI;

/// <summary>
/// CRUD sekmeleri için ortak düzen: üstte tablo, altta form kartı.
/// </summary>
internal static class CrudPageLayout
{
    public static void Mount(TabPage page, DataGridView grid, Control formContent, string baslik, string? altBaslik = null)
    {
        AppTheme.StyleTabPage(page);
        AppTheme.StyleGrid(grid);

        var root = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };

        var header = AppTheme.CreateHeaderPanel(baslik, altBaslik);
        header.Dock = DockStyle.Top;

        var body = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = AppTheme.Background
        };
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));

        var gridCard = AppTheme.CreateCard();
        gridCard.Dock = DockStyle.Fill;
        grid.Dock = DockStyle.Fill;
        gridCard.Controls.Add(grid);

        var formCard = AppTheme.CreateCard();
        formCard.Dock = DockStyle.Fill;
        var formScroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(8, 4, 8, 12) };
        var formFlow = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            WrapContents = false,
            Dock = DockStyle.Top,
            Padding = new Padding(8, 8, 16, 16),
            MinimumSize = new Size(560, 0)
        };
        formFlow.Controls.Add(formContent);
        formScroll.Controls.Add(formFlow);
        formCard.Controls.Add(formScroll);

        body.Controls.Add(gridCard, 0, 0);
        body.Controls.Add(formCard, 0, 1);

        root.Controls.Add(body);
        root.Controls.Add(header);
        page.Controls.Add(root);
    }
}
