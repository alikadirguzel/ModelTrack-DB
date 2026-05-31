namespace AIModelManagement.Entities;

public class ModelYayinlama
{
    public string YayinId { get; set; } = "";
    public string ModelId { get; set; } = "";
    public string DonanimId { get; set; } = "";
    public DateTime YayinTarihi { get; set; }
    public bool AktifMi { get; set; }
}
