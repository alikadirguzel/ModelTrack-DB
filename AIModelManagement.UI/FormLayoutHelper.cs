namespace AIModelManagement.UI;

internal static class FormLayoutHelper
{
    public static Control Satir(string etiket, Control input, int labelWidth = 170)
    {
        AppTheme.StyleInput(input);

        var inputWidth = input is NumericUpDown ? 220 : 340;
        if (input is NumericUpDown nud)
            AppTheme.StyleNumericUpDown(nud, inputWidth);
        else if (input.Width < inputWidth)
            input.Width = inputWidth;

        var p = new TableLayoutPanel
        {
            ColumnCount = 2,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 14),
            Width = 560,
            MinimumSize = new Size(560, input.Height + 8)
        };
        p.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, labelWidth));
        p.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, inputWidth + 20));
        p.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var lbl = new Label
        {
            Text = etiket,
            AutoSize = false,
            Size = new Size(labelWidth - 4, Math.Max(34, input.Height)),
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = AppTheme.TextMuted,
            Font = AppTheme.InputFont
        };
        input.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        p.Controls.Add(lbl, 0, 0);
        p.Controls.Add(input, 1, 0);
        return p;
    }

    public static FlowLayoutPanel ButonCubugu(params Button[] buttons)
    {
        var flow = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Margin = new Padding(0, 12, 0, 0),
            Width = 560
        };
        foreach (var b in buttons)
        {
            b.AutoSize = true;
            b.MinimumSize = new Size(100, 36);
            b.Margin = new Padding(0, 0, 10, 8);
            flow.Controls.Add(b);
        }
        return flow;
    }

    public static Button PrimaryButton(string text, EventHandler onClick)
    {
        var b = new Button { Text = text, AutoSize = true };
        AppTheme.StylePrimaryButton(b);
        b.Click += onClick;
        return b;
    }

    public static Button SecondaryButton(string text, EventHandler onClick)
    {
        var b = new Button { Text = text, AutoSize = true };
        AppTheme.StyleSecondaryButton(b);
        b.Click += onClick;
        return b;
    }

    /// <summary>Tam genişlik form satırı (ML süreç sekmeleri).</summary>
    public static Control SatirTamGenislik(string etiket, Control input, int labelWidth = 200)
    {
        AppTheme.StyleInput(input);
        if (input is NumericUpDown nud)
            AppTheme.StyleNumericUpDown(nud, 280);
        else
        {
            input.MinimumSize = new Size(280, 34);
            input.Dock = DockStyle.Fill;
        }

        var p = new TableLayoutPanel
        {
            ColumnCount = 2,
            Dock = DockStyle.Top,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 20),
            Padding = new Padding(0),
            MinimumSize = new Size(400, 44)
        };
        p.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, labelWidth));
        p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        p.Controls.Add(new Label
        {
            Text = etiket,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = AppTheme.TextMuted,
            Font = AppTheme.InputFont
        }, 0, 0);
        p.Controls.Add(input, 1, 0);
        return p;
    }

    public static Label BilgiBandi(string metin) => new()
    {
        Text = metin,
        Dock = DockStyle.Top,
        AutoSize = true,
        MaximumSize = new Size(10000, 0),
        ForeColor = AppTheme.TextMuted,
        Font = AppTheme.SubtitleFont,
        Margin = new Padding(0, 0, 0, 24),
        Padding = new Padding(0, 0, 0, 8)
    };

    /// <summary>Sekme içeriğini tam sayfa kart olarak yerleştirir.</summary>
    public static void MountTamSayfaSekme(TabPage page, string baslik, string? altBaslik, Control formIcerik)
    {
        AppTheme.StyleTabPage(page);

        var root = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        var header = AppTheme.CreateHeaderPanel(baslik, altBaslik);
        header.Dock = DockStyle.Top;

        var card = AppTheme.CreateCard();
        card.Dock = DockStyle.Fill;
        card.Padding = new Padding(32, 28, 32, 32);

        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        formIcerik.Dock = DockStyle.Top;
        formIcerik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        formIcerik.Width = scroll.ClientSize.Width - 8;
        formIcerik.MinimumSize = new Size(400, 0);

        scroll.Controls.Add(formIcerik);
        scroll.Resize += (_, _) =>
        {
            if (scroll.ClientSize.Width > 100)
                formIcerik.Width = scroll.ClientSize.Width - 24;
        };

        card.Controls.Add(scroll);
        root.Controls.Add(card);
        root.Controls.Add(header);
        page.Controls.Add(root);
    }

    public static Panel TamSayfaFormPanel(params Control[] satirlar)
    {
        var host = new Panel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(4, 8, 4, 16) };
        var y = 8;
        foreach (var s in satirlar)
        {
            s.Location = new Point(8, y);
            s.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            s.Width = host.Width - 24;
            host.Controls.Add(s);
            y += s.Height + s.Margin.Vertical + 12;
        }
        host.Resize += (_, _) =>
        {
            var w = Math.Max(400, host.ClientSize.Width - 24);
            y = 8;
            foreach (Control s in host.Controls)
            {
                s.Width = w;
                s.Location = new Point(8, y);
                y += s.Height + s.Margin.Vertical + 12;
            }
            host.Height = y + 8;
        };
        return host;
    }

    public static Panel CenteredCard(Control content, int maxWidth = 720)
    {
        var outer = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(24) };
        var card = AppTheme.CreateCard();
        card.MaximumSize = new Size(maxWidth, 0);
        card.AutoSize = true;
        card.Anchor = AnchorStyles.Top;
        var flow = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            WrapContents = false,
            Dock = DockStyle.Top,
            Width = maxWidth - 40
        };
        flow.Controls.Add(content);
        card.Controls.Add(flow);
        outer.Controls.Add(card);
        outer.Resize += (_, _) => card.Left = Math.Max(24, (outer.ClientSize.Width - Math.Min(card.Width, maxWidth)) / 2);
        return outer;
    }
}
