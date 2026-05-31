namespace AIModelManagement.UI;

internal static class AppTheme
{
    public static readonly Color Background = Color.FromArgb(236, 240, 245);
    public static readonly Color Surface = Color.White;
    public static readonly Color Primary = Color.FromArgb(37, 99, 235);
    public static readonly Color PrimaryDark = Color.FromArgb(29, 78, 216);
    public static readonly Color Accent = Color.FromArgb(16, 185, 129);
    public static readonly Color Danger = Color.FromArgb(220, 38, 38);
    public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
    public static readonly Color Border = Color.FromArgb(226, 232, 240);
    public static readonly Color TabActive = Color.FromArgb(37, 99, 235);
    public static readonly Color GridHeader = Color.FromArgb(241, 245, 249);

    public static Font TitleFont => new("Segoe UI", 14F, FontStyle.Bold);
    public static Font SubtitleFont => new("Segoe UI", 10F, FontStyle.Regular);
    public static Font TabFont => new("Segoe UI", 10.5F, FontStyle.Regular);
    public static Font InputFont => new("Segoe UI", 11F, FontStyle.Regular);
    public static Font NumericFont => new("Segoe UI", 11F, FontStyle.Regular);

    public static void ApplyToForm(Form form)
    {
        form.BackColor = Background;
        form.Font = new Font("Segoe UI", 9.5F);
    }

    public static TabControl CreateTabControl()
    {
        // Normal: sekme genişliği yazıya göre otomatik (metin kesilmez)
        return new TabControl
        {
            Dock = DockStyle.Fill,
            Font = TabFont,
            Padding = new Point(22, 10),
            SizeMode = TabSizeMode.Normal,
            Multiline = true,
            ItemSize = new Size(0, 44)
        };
    }

    public static void StyleMenuStrip(MenuStrip menu)
    {
        menu.Font = new Font("Segoe UI", 10.5F);
        menu.Padding = new Padding(6, 4, 6, 4);
        menu.AutoSize = true;
    }

    public static void StyleTabPage(TabPage page) => page.BackColor = Background;

    public static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Surface;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Border;
        grid.RowHeadersVisible = false;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = GridHeader;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8);
        grid.ColumnHeadersHeight = 38;
        grid.DefaultCellStyle.BackColor = Surface;
        grid.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
        grid.DefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        grid.RowTemplate.Height = 34;
    }

    public static Panel CreateCard()
    {
        return new Panel
        {
            BackColor = Surface,
            Padding = new Padding(20),
            BorderStyle = BorderStyle.FixedSingle
        };
    }

    public static Panel CreateHeaderPanel(string title, string? subtitle = null)
    {
        var panel = new Panel { Dock = DockStyle.Top, Height = subtitle is null ? 56 : 76, Padding = new Padding(8, 8, 8, 10) };
        panel.Controls.Add(new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 34,
            Font = TitleFont,
            ForeColor = Color.FromArgb(15, 23, 42),
            AutoEllipsis = false
        });
        if (!string.IsNullOrEmpty(subtitle))
        {
            panel.Controls.Add(new Label
            {
                Text = subtitle,
                Dock = DockStyle.Top,
                Height = 22,
                Font = SubtitleFont,
                ForeColor = TextMuted
            });
        }
        return panel;
    }

    public static void StylePrimaryButton(Button btn)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.BackColor = Primary;
        btn.ForeColor = Color.White;
        btn.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        btn.Cursor = Cursors.Hand;
        btn.Padding = new Padding(12, 6, 12, 6);
        btn.Height = 40;
        btn.MouseEnter += (_, _) => btn.BackColor = PrimaryDark;
        btn.MouseLeave += (_, _) => btn.BackColor = Primary;
    }

    public static void StyleSecondaryButton(Button btn)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderColor = Border;
        btn.FlatAppearance.BorderSize = 1;
        btn.BackColor = Surface;
        btn.ForeColor = Color.FromArgb(51, 65, 85);
        btn.Cursor = Cursors.Hand;
        btn.Height = 36;
    }

    public static void StyleInput(Control c)
    {
        c.Font = InputFont;
        switch (c)
        {
            case TextBox tb:
                tb.Height = 34;
                if (tb.Width < 280) tb.Width = 320;
                break;
            case ComboBox cb:
                cb.Height = 34;
                if (cb.Width < 280) cb.Width = 320;
                break;
            case NumericUpDown nud:
                StyleNumericUpDown(nud);
                break;
        }
    }

    public static void StyleNumericUpDown(NumericUpDown nud, int width = 200)
    {
        nud.Font = NumericFont;
        nud.Height = 38;
        nud.Width = width;
        nud.MinimumSize = new Size(width, 38);
        nud.TextAlign = HorizontalAlignment.Center;
        nud.BorderStyle = BorderStyle.FixedSingle;
        nud.Margin = new Padding(0, 2, 0, 2);
    }

    public static GroupBox CreateGroupBox(string title) => new()
    {
        Text = "  " + title,
        Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
        ForeColor = Color.FromArgb(30, 41, 59),
        BackColor = Surface,
        Padding = new Padding(16, 12, 16, 16),
        AutoSize = true
    };
}
