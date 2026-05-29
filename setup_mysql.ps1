$connectionString = "Server=localhost;Database=LogisticsDb;Uid=root;Pwd="
$sql = Get-Content -Path "d:\Logistics\database\LogisticsDb_mysql.sql" -Raw

$connection = New-Object MySql.Data.MySqlClient.MySqlConnection
$connection.ConnectionString = $connectionString
$connection.Open()

$command = $connection.CreateCommand()
$command.CommandText = $sql
$command.ExecuteNonQuery()

$connection.Close()

Write-Host "Database setup complete."