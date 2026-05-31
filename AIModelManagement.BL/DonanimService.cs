using System.Data;
using AIModelManagement.DAL;
using AIModelManagement.Entities;

namespace AIModelManagement.BL;

public class DonanimService
{
    private readonly DonanimDal _dal = new();

    public DataTable Listele() => _dal.Hepsi();

    public void Ekle(Donanim d)
    {
        Dogrula(d);
        _dal.Ekle(d);
    }

    public void Guncelle(Donanim d)
    {
        Dogrula(d);
        _dal.Guncelle(d);
    }

    public void Sil(string id)
    {
        ValidationHelper.RequireNotEmpty(id, "Donanım ID");
        _dal.Sil(id);
    }

    private static void Dogrula(Donanim d)
    {
        ValidationHelper.RequireNotEmpty(d.DonanimId, "Donanım ID");
        ValidationHelper.RequireNotEmpty(d.CihazAdi, "Cihaz adı");
        ValidationHelper.RequireOneOf(d.Tipi, "Cihaz tipi", Sabitler.DonanimTipleri);
        ValidationHelper.RequireNotEmpty(d.BellekKapasitesi, "Bellek kapasitesi");
    }
}
