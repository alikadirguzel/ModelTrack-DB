namespace AIModelManagement.Entities;

public class EgitimMetrik
{
    public string MetrikId { get; set; } = "";
    public string ModelId { get; set; } = "";
    public float Accuracy { get; set; }
    public float Loss { get; set; }
    public float F1Score { get; set; }
    public int EpochSayisi { get; set; }
}
