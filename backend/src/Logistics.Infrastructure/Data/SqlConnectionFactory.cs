using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace Logistics.Infrastructure.Data;

public sealed class SqlConnectionFactory(IConfiguration configuration)
{
    public async Task<SqliteConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken)
    {
        var connectionString = configuration.GetConnectionString("LogisticsDb")
            ?? throw new InvalidOperationException("Connection string 'LogisticsDb' is missing.");

        var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}

