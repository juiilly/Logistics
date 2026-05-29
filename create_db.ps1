$connectionString = "Server=(localdb)\MSSQLLocalDB;Database=master;Trusted_Connection=True;TrustServerCertificate=True"
$sql = @"
IF DB_ID('LogisticsDb') IS NULL
BEGIN
    CREATE DATABASE LogisticsDb;
END
GO
"@

$connection = New-Object System.Data.SqlClient.SqlConnection
$connection.ConnectionString = $connectionString
$connection.Open()

$command = $connection.CreateCommand()
$command.CommandText = $sql
$command.ExecuteNonQuery()

$connection.Close()

Write-Host "Database created or already exists."