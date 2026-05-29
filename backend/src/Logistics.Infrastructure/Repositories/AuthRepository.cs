using Logistics.Application.Interfaces;
using Logistics.Domain.Entities;
using Logistics.Infrastructure.Data;
using Microsoft.Data.Sqlite;

namespace Logistics.Infrastructure.Repositories;

public sealed class AuthRepository(SqlConnectionFactory connectionFactory) : IAuthRepository
{
    public async Task<UserAccount?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, FullName, Email, PasswordHash, PasswordSalt, Role, IsActive
            FROM Users
            WHERE Email = @Email
            LIMIT 1
            """;
        command.Parameters.AddWithValue("@Email", email);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new UserAccount
        {
            Id = reader.GetInt32(0),
            FullName = reader.GetString(1),
            Email = reader.GetString(2),
            PasswordHash = reader.GetString(3),
            PasswordSalt = reader.GetString(4),
            Role = reader.GetString(5),
            IsActive = reader.GetBoolean(6)
        };
    }
}

