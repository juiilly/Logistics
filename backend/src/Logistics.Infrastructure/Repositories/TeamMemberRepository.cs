using Logistics.Application.Interfaces;
using Logistics.Domain.Entities;
using Logistics.Infrastructure.Data;
using Microsoft.Data.Sqlite;

namespace Logistics.Infrastructure.Repositories;

public sealed class TeamMemberRepository(SqlConnectionFactory connectionFactory) : ITeamMemberRepository
{
    public async Task<IReadOnlyList<TeamMember>> GetAllAsync(CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var members = new List<TeamMember>();

        await using (var command = connection.CreateCommand())
        {
            command.CommandText = """
                SELECT Id, Name, CreatedAt, UpdatedAt
                FROM TeamMembers
                ORDER BY Id DESC
                """;

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                members.Add(ReadMember(reader));
            }
        }

        foreach (var member in members)
        {
            await LoadDetailsAsync(connection, null, member, cancellationToken);
        }

        return members;
    }

    public async Task<TeamMember?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        TeamMember? member = null;

        await using (var command = connection.CreateCommand())
        {
            command.CommandText = """
                SELECT Id, Name, CreatedAt, UpdatedAt
                FROM TeamMembers
                WHERE Id = @Id
                """;
            command.Parameters.AddWithValue("@Id", id);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (await reader.ReadAsync(cancellationToken))
            {
                member = ReadMember(reader);
            }
        }

        if (member is not null)
        {
            await LoadDetailsAsync(connection, null, member, cancellationToken);
        }

        return member;
    }

    public async Task<TeamMember> CreateAsync(TeamMember member, CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            await using var command = connection.CreateCommand();
            command.Transaction = (SqliteTransaction)transaction;
            command.CommandText = """
                INSERT INTO TeamMembers (Name)
                VALUES (@Name)
                """;
            command.Parameters.AddWithValue("@Name", member.Name);

            await command.ExecuteNonQueryAsync(cancellationToken);

            // Get the inserted ID
            command.CommandText = "SELECT last_insert_rowid()";
            command.Parameters.Clear();
            member.Id = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));

            // Get CreatedAt
            command.CommandText = "SELECT CreatedAt FROM TeamMembers WHERE Id = @Id";
            command.Parameters.AddWithValue("@Id", member.Id);
            member.CreatedAt = (DateTime)await command.ExecuteScalarAsync(cancellationToken);

            await SaveDetailsAsync(connection, (SqliteTransaction)transaction, member, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return member;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> UpdateAsync(TeamMember member, CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            await using (var command = connection.CreateCommand())
            {
                command.Transaction = (SqliteTransaction)transaction;
                command.CommandText = """
                    UPDATE TeamMembers
                    SET Name = @Name, UpdatedAt = datetime('now')
                    WHERE Id = @Id
                    """;
                command.Parameters.AddWithValue("@Id", member.Id);
                command.Parameters.AddWithValue("@Name", member.Name);

                if (await command.ExecuteNonQueryAsync(cancellationToken) == 0)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return false;
                }
            }

            await DeleteDetailsAsync(connection, (SqliteTransaction)transaction, member.Id, cancellationToken);
            await SaveDetailsAsync(connection, (SqliteTransaction)transaction, member, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return true;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM dbo.TeamMembers WHERE Id = @Id";
        command.Parameters.AddWithValue("@Id", id);
        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    private static TeamMember ReadMember(System.Data.Common.DbDataReader reader)
    {
        return new TeamMember
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            CreatedAt = reader.GetDateTime(2),
            UpdatedAt = reader.IsDBNull(3) ? null : reader.GetDateTime(3)
        };
    }

    private static async Task LoadDetailsAsync(SqliteConnection connection, SqliteTransaction? transaction, TeamMember member, CancellationToken cancellationToken)
    {
        member.Emails = await ReadStringListAsync(connection, transaction,
            "SELECT Email FROM TeamMemberEmails WHERE TeamMemberId = @Id ORDER BY Id", member.Id, cancellationToken);
        member.Contacts = await ReadStringListAsync(connection, transaction,
            "SELECT ContactNumber FROM TeamMemberContacts WHERE TeamMemberId = @Id ORDER BY Id", member.Id, cancellationToken);
        member.Addresses = await ReadStringListAsync(connection, transaction,
            "SELECT AddressLine FROM TeamMemberAddresses WHERE TeamMemberId = @Id ORDER BY Id", member.Id, cancellationToken);
    }

    private static async Task<List<string>> ReadStringListAsync(SqliteConnection connection, SqliteTransaction? transaction, string sql, int memberId, CancellationToken cancellationToken)
    {
        var values = new List<string>();
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        command.Parameters.AddWithValue("@Id", memberId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            values.Add(reader.GetString(0));
        }

        return values;
    }

    private static async Task DeleteDetailsAsync(SqliteConnection connection, SqliteTransaction transaction, int memberId, CancellationToken cancellationToken)
    {
        foreach (var table in new[] { "TeamMemberEmails", "TeamMemberContacts", "TeamMemberAddresses" })
        {
            await using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = $"DELETE FROM {table} WHERE TeamMemberId = @Id";
            command.Parameters.AddWithValue("@Id", memberId);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static async Task SaveDetailsAsync(SqliteConnection connection, SqliteTransaction transaction, TeamMember member, CancellationToken cancellationToken)
    {
        await InsertValuesAsync(connection, transaction, "TeamMemberEmails", "Email", member.Id, member.Emails, cancellationToken);
        await InsertValuesAsync(connection, transaction, "TeamMemberContacts", "ContactNumber", member.Id, member.Contacts, cancellationToken);
        await InsertValuesAsync(connection, transaction, "TeamMemberAddresses", "AddressLine", member.Id, member.Addresses, cancellationToken);
    }

    private static async Task InsertValuesAsync(SqliteConnection connection, SqliteTransaction transaction, string table, string column, int memberId, IEnumerable<string> values, CancellationToken cancellationToken)
    {
        foreach (var value in values)
        {
            await using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = $"INSERT INTO {table} (TeamMemberId, {column}) VALUES (@TeamMemberId, @Value)";
            command.Parameters.AddWithValue("@TeamMemberId", memberId);
            command.Parameters.AddWithValue("@Value", value);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}

