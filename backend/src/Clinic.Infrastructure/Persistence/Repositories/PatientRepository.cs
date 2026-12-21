using Clinic.Application.Abstractions.Persistence;
using Clinic.Domain.Entities;
using Dapper;

namespace Clinic.Infrastructure.Persistence.Repositories;

public sealed class PatientRepository(IDbConnectionFactory connectionFactory) : IPatientRepository
{
    private const string SelectColumns = """
        Id, DoctorId, NameAr, NameEn, Gender, DateOfBirth, PhoneNumber, NationalId,
        Address, CreatedAt, IsDeleted, DeletedAt
        """;

    public async Task AddAsync(Patient patient, CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO dbo.Patients
                (Id, DoctorId, NameAr, NameEn, Gender, DateOfBirth, PhoneNumber, NationalId, Address, CreatedAt)
            VALUES
                (@Id, @DoctorId, @NameAr, @NameEn, @Gender, @DateOfBirth, @PhoneNumber, @NationalId, @Address, @CreatedAt);
            """;

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        await connection.ExecuteAsync(new CommandDefinition(
            sql,
            new
            {
                patient.Id,
                patient.DoctorId,
                patient.NameAr,
                patient.NameEn,
                Gender = (byte)patient.Gender,
                patient.DateOfBirth,
                patient.PhoneNumber,
                patient.NationalId,
                patient.Address,
                patient.CreatedAt
            },
            cancellationToken: cancellationToken));
    }

    public async Task<bool> NationalIdExistsAsync(string nationalId, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT CASE WHEN EXISTS (
                SELECT 1 FROM dbo.Patients WHERE NationalId = @NationalId AND IsDeleted = 0
            ) THEN 1 ELSE 0 END;
            """;

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        return await connection.ExecuteScalarAsync<bool>(
            new CommandDefinition(sql, new { NationalId = nationalId }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<Patient>> GetByDoctorAsync(Guid doctorId, CancellationToken cancellationToken)
    {
        var sql = $"""
            SELECT {SelectColumns}
            FROM dbo.Patients
            WHERE DoctorId = @DoctorId AND IsDeleted = 0
            ORDER BY CreatedAt DESC;
            """;

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        var patients = await connection.QueryAsync<Patient>(
            new CommandDefinition(sql, new { DoctorId = doctorId }, cancellationToken: cancellationToken));

        return patients.ToList();
    }

    public async Task<Patient?> GetByIdAsync(Guid id, Guid doctorId, CancellationToken cancellationToken)
    {
        var sql = $"""
            SELECT {SelectColumns}
            FROM dbo.Patients
            WHERE Id = @Id AND DoctorId = @DoctorId AND IsDeleted = 0;
            """;

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<Patient>(
            new CommandDefinition(sql, new { Id = id, DoctorId = doctorId }, cancellationToken: cancellationToken));
    }

    public async Task SaveDeletionAsync(Patient patient, CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE dbo.Patients
            SET IsDeleted = @IsDeleted, DeletedAt = @DeletedAt
            WHERE Id = @Id;
            """;

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        await connection.ExecuteAsync(new CommandDefinition(
            sql,
            new { patient.Id, patient.IsDeleted, patient.DeletedAt },
            cancellationToken: cancellationToken));
    }
}
