using System.Data;
using AIModelManagement.DAL;
using AIModelManagement.Entities;

namespace AIModelManagement.BL;

public class VeriSetiService
{
    private readonly VeriSetiDal _dal = new();

    public DataTable Listele() => _dal.Hepsi();

    public DataTable Ara(string filtre) => _dal.Bul(filtre);

    public void Ekle(VeriSeti v)
    {
        Dogrula(v);
        _dal.Ekle(v);
    }

    public void Guncelle(VeriSeti v)
    {
        Dogrula(v);
        _dal.Guncelle(v);
    }

    public void Sil(string id)
    {
        ValidationHelper.RequireNotEmpty(id, "Veri seti ID");
        _dal.Sil(id);
    }

    private static void Dogrula(VeriSeti v)
    {
        ValidationHelper.RequireNotEmpty(v.VerisetiId, "Veri seti ID");
        ValidationHelper.RequireNotEmpty(v.Adi, "Ad");
        ValidationHelper.RequireNotEmpty(v.Kategori, "Kategori");
        ValidationHelper.RequireOneOf(v.FormatTipi, "Format tipi", Sabitler.FormatTipleri);
        if (v.VeriSayisi < 0)
            throw new ArgumentException("Veri sayısı negatif olamaz.");
        ValidationHelper.RequireNotEmpty(v.OlusturanId, "Oluşturan kullanıcı");
    }
}
