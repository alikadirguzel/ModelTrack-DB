namespace AIModelManagement.UI;

internal static class UiHelper
{
    public static void RunSafe(Action action, string islemAdi)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            var mesaj = ex.InnerException?.Message ?? ex.Message;
            MessageBox.Show($"{islemAdi} başarısız:\n{mesaj}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public static string GridCell(DataGridViewRow row, string column, int fallbackIndex = 0)
    {
        if (row.DataGridView?.Columns.Contains(column) == true)
            return row.Cells[column].Value?.ToString() ?? "";
        return row.Cells[fallbackIndex].Value?.ToString() ?? "";
    }
}
