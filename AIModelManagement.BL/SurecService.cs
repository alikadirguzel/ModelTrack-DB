using System.Data;
using AIModelManagement.DAL;
using AIModelManagement.Entities;

namespace AIModelManagement.BL;

public class SurecService
{
    private readonly SurecDal _dal = new();

    public DataTable EgitimeHazirVerisetleri() => _dal.EgitimeHazirVerisetleri();

    public DataTable SurecDashboard() => _dal.SurecDashboard();

    public DataTable VerisetineGoreModeller(string verisetiId)
    {
        ValidationHelper.RequireNotEmpty(verisetiId, "Veri seti ID");
        return _dal.VerisetineGoreModeller(verisetiId);
    }

    public DataRow? ModelMetrikOzet(string modelId)
    {
        ValidationHelper.RequireNotEmpty(modelId, "Model ID");
        var table = _dal.ModelMetrikOzet(modelId);
        return table.Rows.Count > 0 ? table.Rows[0] : null;
    }

    public void EgitimKaydet(EgitimKayitIstegi e)
    {
        ValidationHelper.RequireNotEmpty(e.ModelId, "Model ID");
        ValidationHelper.RequireNotEmpty(e.ModelAdi, "Model adı");
        ValidationHelper.RequireNotEmpty(e.Mimari, "Mimari");
        ValidationHelper.RequireNotEmpty(e.Framework, "Framework");
        ValidationHelper.RequireNotEmpty(e.VerisetiId, "Veri seti ID");
        ValidationHelper.RequireNotEmpty(e.OlusturanId, "Veri bilimci ID");
        ValidationHelper.RequireNotEmpty(e.MetrikId, "Metrik ID");

        if (e.Accuracy is < 0 or > 1)
            throw new ArgumentException("Accuracy 0-1 aralığında olmalıdır.");
        if (e.Loss < 0)
            throw new ArgumentException("Loss negatif olamaz.");
        if (e.F1Score is < 0 or > 1)
            throw new ArgumentException("F1 skoru 0-1 aralığında olmalıdır.");
        if (e.EpochSayisi < 1)
            throw new ArgumentException("Epoch sayısı en az 1 olmalıdır.");

        _dal.EgitimKaydet(e);
    }

    public static string KaliteDurumuMetni(float accuracy, float loss) =>
        EgitimMetrikService.YayinIcinUygun(accuracy, loss)
            ? "Yayına hazır (Accuracy ≥ %50, Loss ≤ 0.80)"
            : "Yetersiz — canlıya alınamaz";
}
