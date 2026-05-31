namespace AIModelManagement.BL;

/// <summary>
/// İş katmanı servislerine tek noktadan erişim (sunum katmanı için).
/// </summary>
public static class AppServices
{
    public static KullaniciService Kullanicilar { get; } = new();
    public static VeriSetiService VeriSetleri { get; } = new();
    public static EtiketlemeGoreviService EtiketlemeGorevleri { get; } = new();
    public static ModelService Modeller { get; } = new();
    public static EgitimMetrikService Metrikler { get; } = new();
    public static DonanimService Donanimlar { get; } = new();
    public static YayinlamaService Yayinlamalar { get; } = new();
    public static RaporService Raporlar { get; } = new();
    public static SurecService Surec { get; } = new();
}
