using System.Data;
using AIModelManagement.DAL;
using AIModelManagement.Entities;

namespace AIModelManagement.BL;

public class YayinlamaService
{
    private readonly YayinlamaDal _dal = new();

    public DataTable ListeleDetay() => _dal.Detay();

    public void Ekle(ModelYayinlama y)
    {
        ValidationHelper.RequireNotEmpty(y.YayinId, "Yayın ID");
        ValidationHelper.RequireNotEmpty(y.ModelId, "Model ID");
        ValidationHelper.RequireNotEmpty(y.DonanimId, "Donanım ID");
        _dal.Ekle(y);
    }

    public void Guncelle(ModelYayinlama y)
    {
        ValidationHelper.RequireNotEmpty(y.YayinId, "Yayın ID");
        ValidationHelper.RequireNotEmpty(y.ModelId, "Model ID");
        ValidationHelper.RequireNotEmpty(y.DonanimId, "Donanım ID");
        _dal.Guncelle(y);
    }

    public void Sil(string id)
    {
        ValidationHelper.RequireNotEmpty(id, "Yayın ID");
        _dal.Sil(id);
    }
}
