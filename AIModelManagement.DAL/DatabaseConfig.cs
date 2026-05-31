namespace AIModelManagement.DAL;

/// <summary>
/// Bağlantı dizesi yalnızca sunum katmanından (Program.cs) atanır.
/// </summary>
public static class DatabaseConfig
{
    public static string ConnectionString { get; set; } = "";
}
