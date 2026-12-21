using Clinic.Domain.Entities;

namespace Clinic.Application.Abstractions.Persistence;

public interface IDoctorRepository
{
    Task<Doctor?> GetByUsernameAsync(string username, CancellationToken cancellationToken);
}
