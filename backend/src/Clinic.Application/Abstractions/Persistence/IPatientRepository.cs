using Clinic.Domain.Entities;

namespace Clinic.Application.Abstractions.Persistence;

public interface IPatientRepository
{
    Task AddAsync(Patient patient, CancellationToken cancellationToken);

    Task<bool> NationalIdExistsAsync(string nationalId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Patient>> GetByDoctorAsync(Guid doctorId, CancellationToken cancellationToken);

    Task<Patient?> GetByIdAsync(Guid id, Guid doctorId, CancellationToken cancellationToken);

    Task SaveDeletionAsync(Patient patient, CancellationToken cancellationToken);
}
