using Microsoft.Data.Sqlite;

class Program
{
    static void Main()
    {
        using var connection = new SqliteConnection("Data Source=LogisticsDb.db");
        connection.Open();

        var sql = System.IO.File.ReadAllText("../../../database/LogisticsDb_sqlite.sql");

        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();

        Console.WriteLine("Database setup complete.");
    }
}