using System.Data;
using AIModelManagement.Entities;

namespace AIModelManagement.DAL;

public class EtiketlemeGoreviDal
{
    public DataTable Detay() => StoredProcedureExecutor.ExecuteQuery("ai_EtiketlemeGoreviDetay");

    public void Ekle(EtiketlemeGorevi g) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_EtiketlemeGoreviEkle",
            StoredProcedureExecutor.P("gid", g.GorevId),
            StoredProcedureExecutor.P("vsid", g.VerisetiId),
            StoredProcedureExecutor.P("kid", g.KullaniciId),
            StoredProcedureExecutor.P("durum", g.Durum),
            StoredProcedureExecutor.P("sure", g.HarcananSure));

    public void Guncelle(EtiketlemeGorevi g) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_EtiketlemeGoreviGuncelle",
            StoredProcedureExecutor.P("gid", g.GorevId),
            StoredProcedureExecutor.P("vsid", g.VerisetiId),
            StoredProcedureExecutor.P("kid", g.KullaniciId),
            StoredProcedureExecutor.P("durum", g.Durum),
            StoredProcedureExecutor.P("sure", g.HarcananSure));

    public void Sil(string id) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_EtiketlemeGoreviSil",
            StoredProcedureExecutor.P("id", id));
}
