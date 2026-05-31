using System.Data;
using AIModelManagement.DAL;
using AIModelManagement.Entities;

namespace AIModelManagement.BL;

public class EgitimMetrikService
{
    private readonly EgitimMetrikDal _dal = new();

    public DataTable ListeleDetay() => _dal.Detay();

    public void Ekle(EgitimMetrik m)
    {
        Dogrula(m);
        _dal.Ekle(m);
    }

    public void Guncelle(EgitimMetrik m)
    {
        Dogrula(m);
        _dal.Guncelle(m);
    }

    public void Sil(string id)
    {
        ValidationHelper.RequireNotEmpty(id, "Metrik ID");
        _dal.Sil(id);
    }

    private static void Dogrula(EgitimMetrik m)
    {
        ValidationHelper.RequireNotEmpty(m.MetrikId, "Metrik ID");
        ValidationHelper.RequireNotEmpty(m.ModelId, "Model ID");
        if (m.Accuracy is < 0 or > 1)
            throw new ArgumentException("Accuracy 0-1 aralığında olmalıdır.");
        if (m.Loss < 0)
            throw new ArgumentException("Loss negatif olamaz.");
        if (m.F1Score is < 0 or > 1)
            throw new ArgumentException("F1 skoru 0-1 aralığında olmalıdır.");
        if (m.EpochSayisi < 1)
            throw new ArgumentException("Epoch sayısı en az 1 olmalıdır.");
    }

    public static bool YayinIcinUygun(float accuracy, float loss) =>
        accuracy >= 0.50f && loss <= 0.80f;
}
