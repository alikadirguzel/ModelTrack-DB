using AIModelManagement.DAL;

namespace AIModelManagement.UI;

public class ConnectionForm : Form
{
    private readonly TextBox _txtServer = new() { Width = 280 };
    private readonly TextBox _txtPort = new() { Width = 80, Text = "3306" };
    private readonly TextBox _txtDatabase = new() { Width = 280, Text = "ai_model_management" };
    private readonly TextBox _txtUser = new() { Width = 280, Text = "root" };
    private readonly TextBox _txtPassword = new() { Width = 280, UseSystemPasswordChar = true };

    public ConnectionForm(string? mevcutBaglanti = null)
    {
        _txtServer.Text = "localhost";
        AppTheme.ApplyToForm(this);
        Text = "MySQL Bağlantı Ayarları";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(420, 320);

        if (!string.IsNullOrWhiteSpace(mevcutBaglanti))
            ParseConnectionString(mevcutBaglanti);

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 7,
            Padding = new Padding(12)
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        void AddRow(int row, string label, Control control)
        {
            panel.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
            panel.Controls.Add(control, 1, row);
        }

        AddRow(0, "Sunucu", _txtServer);
        AddRow(1, "Port", _txtPort);
        AddRow(2, "Veritabanı", _txtDatabase);
        AddRow(3, "Kullanıcı", _txtUser);
        AddRow(4, "Şifre", _txtPassword);

        var btnTest = new Button { Text = "Bağlantıyı Test Et", Width = 140 };
        var btnOk = new Button { Text = "Kaydet ve Devam", Width = 140, DialogResult = DialogResult.OK };
        var flow = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 48, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8) };
        flow.Controls.Add(btnOk);
        flow.Controls.Add(btnTest);

        btnTest.Click += (_, _) => UiHelper.RunSafe(() =>
        {
            DatabaseConfig.ConnectionString = OlusturBaglantiDizesi();
            StoredProcedureExecutor.TestConnection();
            MessageBox.Show("Bağlantı başarılı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }, "Bağlantı testi");

        AcceptButton = btnOk;
        Controls.Add(panel);
        Controls.Add(flow);
    }

    public string OlusturBaglantiDizesi() =>
        $"Server={_txtServer.Text.Trim()};Port={_txtPort.Text.Trim()};Database={_txtDatabase.Text.Trim()};" +
        $"User ID={_txtUser.Text.Trim()};Password={_txtPassword.Text};Charset=utf8mb4;";

    private void ParseConnectionString(string cs)
    {
        foreach (var part in cs.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            var kv = part.Split('=', 2);
            if (kv.Length != 2) continue;
            var key = kv[0].Trim().ToLowerInvariant();
            var val = kv[1].Trim();
            switch (key)
            {
                case "server": _txtServer.Text = val; break;
                case "port": _txtPort.Text = val; break;
                case "database": _txtDatabase.Text = val; break;
                case "user id": _txtUser.Text = val; break;
                case "password": _txtPassword.Text = val; break;
            }
        }
    }
}
