using AIModelManagement.DAL;

namespace AIModelManagement.BL;

public class RaporService
{
    private readonly RaporDal _dal = new();

    public float VerisetiOrtalamaF1(string verisetiId)
    {
        ValidationHelper.RequireNotEmpty(verisetiId, "Veri seti ID");
        return _dal.VerisetiOrtalamaF1(verisetiId);
    }

    public int PersonelToplamSure(string kullaniciId)
    {
        ValidationHelper.RequireNotEmpty(kullaniciId, "Kullanıcı ID");
        return _dal.PersonelToplamSure(kullaniciId);
    }
}
