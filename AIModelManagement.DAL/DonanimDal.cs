using System.Data;
using AIModelManagement.Entities;

namespace AIModelManagement.DAL;

public class DonanimDal
{
    public DataTable Hepsi() => StoredProcedureExecutor.ExecuteQuery("ai_DonanimlarHepsi");

    public void Ekle(Donanim d) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_DonanimEkle",
            StoredProcedureExecutor.P("id", d.DonanimId),
            StoredProcedureExecutor.P("ad", d.CihazAdi),
            StoredProcedureExecutor.P("tipi", d.Tipi),
            StoredProcedureExecutor.P("bkapasite", d.BellekKapasitesi));

    public void Guncelle(Donanim d) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_DonanimGuncelle",
            StoredProcedureExecutor.P("id", d.DonanimId),
            StoredProcedureExecutor.P("ad", d.CihazAdi),
            StoredProcedureExecutor.P("tipi", d.Tipi),
            StoredProcedureExecutor.P("bkapasite", d.BellekKapasitesi));

    public void Sil(string id) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_DonanimSil",
            StoredProcedureExecutor.P("id", id));
}
