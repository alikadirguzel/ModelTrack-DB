using System.Data;
using AIModelManagement.Entities;

namespace AIModelManagement.DAL;

public class VeriSetiDal
{
    public DataTable Hepsi() => StoredProcedureExecutor.ExecuteQuery("ai_VerisetleriHepsi");

    public DataTable Bul(string filtre) =>
        StoredProcedureExecutor.ExecuteQuery("ai_VerisetiBul",
            StoredProcedureExecutor.P("filtre", filtre));

    public void Ekle(VeriSeti v) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_VerisetiEkle",
            StoredProcedureExecutor.P("id", v.VerisetiId),
            StoredProcedureExecutor.P("ad", v.Adi),
            StoredProcedureExecutor.P("kat", v.Kategori),
            StoredProcedureExecutor.P("ftipi", v.FormatTipi),
            StoredProcedureExecutor.P("sayi", v.VeriSayisi),
            StoredProcedureExecutor.P("ouid", v.OlusturanId));

    public void Guncelle(VeriSeti v) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_VerisetiGuncelle",
            StoredProcedureExecutor.P("id", v.VerisetiId),
            StoredProcedureExecutor.P("ad", v.Adi),
            StoredProcedureExecutor.P("kat", v.Kategori),
            StoredProcedureExecutor.P("ftipi", v.FormatTipi),
            StoredProcedureExecutor.P("sayi", v.VeriSayisi));

    public void Sil(string id) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_VerisetiSil",
            StoredProcedureExecutor.P("id", id));
}
