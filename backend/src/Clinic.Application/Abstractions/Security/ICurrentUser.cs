namespace Clinic.Application.Abstractions.Security;

public interface ICurrentUser
{
    Guid DoctorId { get; }
}
