using Clinic.Application.Abstractions.Persistence;
using Clinic.Domain.Entities;
using Dapper;

namespace Clinic.Infrastructure.Persistence.Repositories;

public sealed class DoctorRepository(IDbConnectionFactory connectionFactory) : IDoctorRepository
{
    public async Task<Doctor?> GetByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT Id, NameAr, NameEn, Username, PasswordHash, CreatedAt, IsDeleted, DeletedAt
            FROM dbo.Doctors
            WHERE Username = @Username AND IsDeleted = 0;
            """;

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<Doctor>(
            new CommandDefinition(sql, new { Username = username }, cancellationToken: cancellationToken));
    }
}
