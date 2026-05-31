using System.Data;

namespace AIModelManagement.UI;

internal static class GridHelper
{
    public static void Bind(DataGridView grid, DataTable? table)
    {
        grid.DataSource = null;
        if (table is null)
        {
            grid.Rows.Clear();
            return;
        }

        AppTheme.StyleGrid(grid);
        grid.DataSource = table;
        grid.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.DisplayedCells);
        if (grid.Columns.Count > 0)
        {
            foreach (DataGridViewColumn col in grid.Columns)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            var last = grid.Columns[grid.Columns.Count - 1];
            last.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        if (grid.Rows.Count > 0)
            grid.Rows[0].Selected = true;
    }
}
