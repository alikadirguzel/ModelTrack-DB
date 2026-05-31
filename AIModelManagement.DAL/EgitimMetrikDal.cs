using System.Data;
using AIModelManagement.Entities;

namespace AIModelManagement.DAL;

public class EgitimMetrikDal
{
    public DataTable Detay() => StoredProcedureExecutor.ExecuteQuery("ai_MetrikDetay");

    public void Ekle(EgitimMetrik m) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_MetrikEkle",
            StoredProcedureExecutor.P("mtid", m.MetrikId),
            StoredProcedureExecutor.P("mid", m.ModelId),
            StoredProcedureExecutor.P("acc", m.Accuracy),
            StoredProcedureExecutor.P("loss", m.Loss),
            StoredProcedureExecutor.P("f1", m.F1Score),
            StoredProcedureExecutor.P("epoch", m.EpochSayisi));

    public void Guncelle(EgitimMetrik m) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_MetrikGuncelle",
            StoredProcedureExecutor.P("mtid", m.MetrikId),
            StoredProcedureExecutor.P("acc", m.Accuracy),
            StoredProcedureExecutor.P("loss", m.Loss),
            StoredProcedureExecutor.P("f1", m.F1Score),
            StoredProcedureExecutor.P("epoch", m.EpochSayisi));

    public void Sil(string id) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_MetrikSil",
            StoredProcedureExecutor.P("id", id));
}
