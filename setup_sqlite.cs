using Microsoft.Data.Sqlite;

var connection = new SqliteConnection("Data Source=LogisticsDb.db");
connection.Open();

var sql = File.ReadAllText("../../../database/LogisticsDb_sqlite.sql");

var command = connection.CreateCommand();
command.CommandText = sql;
command.ExecuteNonQuery();

Console.WriteLine("Database setup complete.");