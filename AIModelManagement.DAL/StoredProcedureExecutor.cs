using System.Data;
using MySqlConnector;

namespace AIModelManagement.DAL;

/// <summary>
/// Tüm veritabanı erişimi yalnızca saklı yordamlar üzerinden yapılır.
/// </summary>
public static class StoredProcedureExecutor
{
    public static DataTable ExecuteQuery(string procedureName, params MySqlParameter[] parameters)
    {
        using var connection = new MySqlConnection(DatabaseConfig.ConnectionString);
        connection.Open();
        using var command = CreateCommand(connection, procedureName, parameters);
        var table = new DataTable();
        using var reader = command.ExecuteReader();
        table.Load(reader);
        return table;
    }

    public static void ExecuteNonQuery(string procedureName, params MySqlParameter[] parameters)
    {
        using var connection = new MySqlConnection(DatabaseConfig.ConnectionString);
        connection.Open();
        using var command = CreateCommand(connection, procedureName, parameters);
        command.ExecuteNonQuery();
    }

    public static object? ExecuteScalar(string procedureName, params MySqlParameter[] parameters)
    {
        using var connection = new MySqlConnection(DatabaseConfig.ConnectionString);
        connection.Open();
        using var command = CreateCommand(connection, procedureName, parameters);
        return command.ExecuteScalar();
    }

    public static void TestConnection()
    {
        using var connection = new MySqlConnection(DatabaseConfig.ConnectionString);
        connection.Open();
    }

    private static MySqlCommand CreateCommand(
        MySqlConnection connection,
        string procedureName,
        MySqlParameter[] parameters)
    {
        var command = new MySqlCommand(procedureName, connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        if (parameters.Length > 0)
            command.Parameters.AddRange(parameters);
        return command;
    }

    public static MySqlParameter P(string name, object? value) =>
        new(name, value ?? DBNull.Value);
}
