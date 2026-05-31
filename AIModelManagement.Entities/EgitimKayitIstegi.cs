namespace AIModelManagement.Entities;

/// <summary>
/// Tek adımda model + eğitim metriklerini kaydetmek için (ML süreç sekmesi).
/// </summary>
public class EgitimKayitIstegi
{
    public string ModelId { get; set; } = "";
    public string ModelAdi { get; set; } = "";
    public string Mimari { get; set; } = "";
    public string Versiyon { get; set; } = "1.0";
    public string Framework { get; set; } = "";
    public string VerisetiId { get; set; } = "";
    public string OlusturanId { get; set; } = "";

    public string MetrikId { get; set; } = "";
    public float Accuracy { get; set; }
    public float Loss { get; set; }
    public float F1Score { get; set; }
    public int EpochSayisi { get; set; }
}
