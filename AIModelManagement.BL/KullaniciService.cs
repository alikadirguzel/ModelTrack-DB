using System.Data;
using AIModelManagement.DAL;
using AIModelManagement.Entities;

namespace AIModelManagement.BL;

public class KullaniciService
{
    private readonly KullaniciDal _dal = new();

    public DataTable Listele() => _dal.Hepsi();

    public DataTable Ara(string filtre) => _dal.Bul(filtre);

    public void Ekle(Kullanici k)
    {
        Dogrula(k);
        _dal.Ekle(k);
    }

    public void Guncelle(Kullanici k)
    {
        Dogrula(k);
        _dal.Guncelle(k);
    }

    public void Sil(string id)
    {
        ValidationHelper.RequireNotEmpty(id, "Kullanıcı ID");
        _dal.Sil(id);
    }

    private static void Dogrula(Kullanici k)
    {
        ValidationHelper.RequireNotEmpty(k.KullaniciId, "Kullanıcı ID");
        ValidationHelper.RequireNotEmpty(k.Ad, "Ad");
        ValidationHelper.RequireNotEmpty(k.Soyad, "Soyad");
        ValidationHelper.RequireNotEmpty(k.Eposta, "E-posta");
        ValidationHelper.RequireOneOf(k.Rol, "Rol", Sabitler.Roller);
    }
}
