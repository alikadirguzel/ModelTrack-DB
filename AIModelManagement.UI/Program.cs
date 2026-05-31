using AIModelManagement.DAL;
using Microsoft.Extensions.Configuration;

namespace AIModelManagement.UI;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .Build();

        DatabaseConfig.ConnectionString = config.GetConnectionString("AiDb") ?? "";

        using var baglantiForm = new ConnectionForm(DatabaseConfig.ConnectionString);
        if (baglantiForm.ShowDialog() != DialogResult.OK)
            return;

        DatabaseConfig.ConnectionString = baglantiForm.OlusturBaglantiDizesi();

        try
        {
            StoredProcedureExecutor.TestConnection();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Veritabanına bağlanılamadı:\n{ex.Message}", "Bağlantı Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            Application.Run(new MainForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Uygulama başlatılamadı:\n{ex.Message}",
                "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
