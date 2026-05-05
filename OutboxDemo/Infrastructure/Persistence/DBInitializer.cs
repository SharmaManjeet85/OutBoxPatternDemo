using Microsoft.Data.Sqlite;

namespace OutboxDemo.Infrastructure.Persistence;

public static class DbInitializer
{
    public static void Initialize(string connectionString)
    {
        using var conn = new SqliteConnection(connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();

        cmd.CommandText = @"
        CREATE TABLE IF NOT EXISTS Orders (
            Id TEXT PRIMARY KEY,
            Product TEXT
        );";

        cmd.ExecuteNonQuery();
    }
}