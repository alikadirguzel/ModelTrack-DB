using System.Data;
using AIModelManagement.Entities;

namespace AIModelManagement.DAL;

public class YayinlamaDal
{
    public DataTable Detay() => StoredProcedureExecutor.ExecuteQuery("ai_YayinlamaDetay");

    public void Ekle(ModelYayinlama y) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_YayinlamaEkle",
            StoredProcedureExecutor.P("yid", y.YayinId),
            StoredProcedureExecutor.P("mid", y.ModelId),
            StoredProcedureExecutor.P("did", y.DonanimId),
            StoredProcedureExecutor.P("tarih", y.YayinTarihi),
            StoredProcedureExecutor.P("aktif", y.AktifMi ? 1 : 0));

    public void Guncelle(ModelYayinlama y) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_YayinlamaGuncelle",
            StoredProcedureExecutor.P("yid", y.YayinId),
            StoredProcedureExecutor.P("mid", y.ModelId),
            StoredProcedureExecutor.P("did", y.DonanimId),
            StoredProcedureExecutor.P("aktif", y.AktifMi ? 1 : 0));

    public void Sil(string id) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_YayinlamaSil",
            StoredProcedureExecutor.P("id", id));
}
