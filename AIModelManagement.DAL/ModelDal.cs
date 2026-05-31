using System.Data;
using AIModelManagement.Entities;

namespace AIModelManagement.DAL;

public class ModelDal
{
    public DataTable Hepsi() => StoredProcedureExecutor.ExecuteQuery("ai_ModellerHepsi");

    public DataTable Detay() => StoredProcedureExecutor.ExecuteQuery("ai_ModelDetay");

    public void Ekle(MlModel m) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_ModelEkle",
            StoredProcedureExecutor.P("mid", m.ModelId),
            StoredProcedureExecutor.P("ad", m.Adi),
            StoredProcedureExecutor.P("mimari", m.Mimari),
            StoredProcedureExecutor.P("versiyon", m.Versiyon),
            StoredProcedureExecutor.P("frm", m.Framework),
            StoredProcedureExecutor.P("vsid", m.VerisetiId),
            StoredProcedureExecutor.P("ouid", m.OlusturanId));

    public void Guncelle(MlModel m) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_ModelGuncelle",
            StoredProcedureExecutor.P("mid", m.ModelId),
            StoredProcedureExecutor.P("ad", m.Adi),
            StoredProcedureExecutor.P("mimari", m.Mimari),
            StoredProcedureExecutor.P("versiyon", m.Versiyon),
            StoredProcedureExecutor.P("frm", m.Framework));

    public void Sil(string id) =>
        StoredProcedureExecutor.ExecuteNonQuery("ai_ModelSil",
            StoredProcedureExecutor.P("id", id));
}
