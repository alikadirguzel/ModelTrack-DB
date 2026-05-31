using System.Data;
using AIModelManagement.Entities;

namespace AIModelManagement.DAL;

public class SurecDal
{
    public DataTable EgitimeHazirVerisetleri() =>
        StoredProcedureExecutor.ExecuteQuery("ai_EgitimeHazirVerisetleri");

    public DataTable SurecDashboard() =>
        StoredProcedureExecutor.ExecuteQuery("ai_MlSurecDashboard");

    public DataTable VerisetineGoreModeller(string verisetiId) =>
        StoredProcedureExecutor.ExecuteQuery("ai_VerisetineGoreModeller",
            StoredProcedureExecutor.P("vs_id", verisetiId));

    public DataTable ModelMetrikOzet(string modelId) =>
        StoredProcedureExecutor.ExecuteQuery("ai_ModelMetrikOzet",
            StoredProcedureExecutor.P("mid", modelId));

    public void EgitimKaydet(EgitimKayitIstegi e) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_EgitimKaydet",
            StoredProcedureExecutor.P("mid", e.ModelId),
            StoredProcedureExecutor.P("mad", e.ModelAdi),
            StoredProcedureExecutor.P("mimari", e.Mimari),
            StoredProcedureExecutor.P("versiyon", e.Versiyon),
            StoredProcedureExecutor.P("frm", e.Framework),
            StoredProcedureExecutor.P("vsid", e.VerisetiId),
            StoredProcedureExecutor.P("ouid", e.OlusturanId),
            StoredProcedureExecutor.P("mtid", e.MetrikId),
            StoredProcedureExecutor.P("acc", e.Accuracy),
            StoredProcedureExecutor.P("loss", e.Loss),
            StoredProcedureExecutor.P("f1", e.F1Score),
            StoredProcedureExecutor.P("epoch", e.EpochSayisi));
}
