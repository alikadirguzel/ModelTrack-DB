using System.Data;
using AIModelManagement.Entities;

namespace AIModelManagement.DAL;

public class KullaniciDal
{
    public DataTable Hepsi() => StoredProcedureExecutor.ExecuteQuery("ai_KullanicilarHepsi");

    public DataTable Bul(string filtre) =>
        StoredProcedureExecutor.ExecuteQuery("ai_KullaniciBul",
            StoredProcedureExecutor.P("filtre", filtre));

    public void Ekle(Kullanici k) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_KullaniciEkle",
            StoredProcedureExecutor.P("id", k.KullaniciId),
            StoredProcedureExecutor.P("ad", k.Ad),
            StoredProcedureExecutor.P("soy", k.Soyad),
            StoredProcedureExecutor.P("mail", k.Eposta),
            StoredProcedureExecutor.P("rol", k.Rol),
            StoredProcedureExecutor.P("tarih", k.KayitTarihi));

    public void Guncelle(Kullanici k) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_KullaniciGuncelle",
            StoredProcedureExecutor.P("id", k.KullaniciId),
            StoredProcedureExecutor.P("ad", k.Ad),
            StoredProcedureExecutor.P("soy", k.Soyad),
            StoredProcedureExecutor.P("mail", k.Eposta),
            StoredProcedureExecutor.P("rol", k.Rol));

    public void Sil(string id) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_KullaniciSil",
            StoredProcedureExecutor.P("id", id));
}
