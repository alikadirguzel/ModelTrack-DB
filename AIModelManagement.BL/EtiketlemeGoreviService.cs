using System.Data;
using AIModelManagement.DAL;
using AIModelManagement.Entities;

namespace AIModelManagement.BL;

public class EtiketlemeGoreviService
{
    private readonly EtiketlemeGoreviDal _dal = new();

    public DataTable ListeleDetay() => _dal.Detay();

    public void Ekle(EtiketlemeGorevi g)
    {
        Dogrula(g);
        _dal.Ekle(g);
    }

    public void Guncelle(EtiketlemeGorevi g)
    {
        Dogrula(g);
        _dal.Guncelle(g);
    }

    public void Sil(string id)
    {
        ValidationHelper.RequireNotEmpty(id, "Görev ID");
        _dal.Sil(id);
    }

    private static void Dogrula(EtiketlemeGorevi g)
    {
        ValidationHelper.RequireNotEmpty(g.GorevId, "Görev ID");
        ValidationHelper.RequireNotEmpty(g.VerisetiId, "Veri seti ID");
        ValidationHelper.RequireNotEmpty(g.KullaniciId, "Kullanıcı ID");
        ValidationHelper.RequireOneOf(g.Durum, "Durum", Sabitler.GorevDurumlari);
        if (g.HarcananSure < 0)
            throw new ArgumentException("Harcanan süre negatif olamaz.");
    }
}
