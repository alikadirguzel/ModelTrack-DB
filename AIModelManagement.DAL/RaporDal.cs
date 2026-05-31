using System.Data;

namespace AIModelManagement.DAL;

public class RaporDal
{
    public float VerisetiOrtalamaF1(string verisetiId)
    {
        var table = StoredProcedureExecutor.ExecuteQuery("ai_FnVerisetiOrtalamaF1",
            StoredProcedureExecutor.P("vs_id", verisetiId));
        if (table.Rows.Count == 0) return 0;
        return Convert.ToSingle(table.Rows[0][0]);
    }

    public int PersonelToplamSure(string kullaniciId)
    {
        var table = StoredProcedureExecutor.ExecuteQuery("ai_FnPersonelToplamSure",
            StoredProcedureExecutor.P("k_id", kullaniciId));
        if (table.Rows.Count == 0) return 0;
        return Convert.ToInt32(table.Rows[0][0]);
    }
}
