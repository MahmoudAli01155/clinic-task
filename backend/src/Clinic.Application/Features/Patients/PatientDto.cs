using Clinic.Domain.Entities;

namespace Clinic.Application.Features.Patients;

public sealed record PatientDto(
    Guid Id,
    string NameAr,
    string NameEn,
    string Gender,
    DateTime DateOfBirth,
    string PhoneNumber,
    string NationalId,
    string? Address,
    DateTime CreatedAt)
{
    public static PatientDto From(Patient patient) => new(
        patient.Id,
        patient.NameAr,
        patient.NameEn,
        patient.Gender.ToString(),
        patient.DateOfBirth,
        patient.PhoneNumber,
        patient.NationalId,
        patient.Address,
        patient.CreatedAt);
}
