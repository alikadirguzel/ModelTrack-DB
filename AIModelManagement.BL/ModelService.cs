using System.Data;
using AIModelManagement.DAL;
using AIModelManagement.Entities;

namespace AIModelManagement.BL;

public class ModelService
{
    private readonly ModelDal _dal = new();

    public DataTable Listele() => _dal.Hepsi();

    public DataTable ListeleDetay() => _dal.Detay();

    public void Ekle(MlModel m)
    {
        Dogrula(m);
        _dal.Ekle(m);
    }

    public void Guncelle(MlModel m)
    {
        Dogrula(m);
        _dal.Guncelle(m);
    }

    public void Sil(string id)
    {
        ValidationHelper.RequireNotEmpty(id, "Model ID");
        _dal.Sil(id);
    }

    private static void Dogrula(MlModel m)
    {
        ValidationHelper.RequireNotEmpty(m.ModelId, "Model ID");
        ValidationHelper.RequireNotEmpty(m.Adi, "Model adı");
        ValidationHelper.RequireNotEmpty(m.Mimari, "Mimari");
        ValidationHelper.RequireNotEmpty(m.Versiyon, "Versiyon");
        ValidationHelper.RequireNotEmpty(m.Framework, "Framework");
        ValidationHelper.RequireNotEmpty(m.VerisetiId, "Veri seti ID");
        ValidationHelper.RequireNotEmpty(m.OlusturanId, "Oluşturan kullanıcı");
    }
}
