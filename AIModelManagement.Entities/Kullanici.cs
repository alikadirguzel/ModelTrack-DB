namespace AIModelManagement.Entities;

public class Kullanici
{
    public string KullaniciId { get; set; } = "";
    public string Ad { get; set; } = "";
    public string Soyad { get; set; } = "";
    public string Eposta { get; set; } = "";
    public string Rol { get; set; } = "";
    public DateTime KayitTarihi { get; set; }
}
