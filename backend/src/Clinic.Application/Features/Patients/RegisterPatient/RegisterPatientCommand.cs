using Clinic.Domain.Enums;
using MediatR;

namespace Clinic.Application.Features.Patients.RegisterPatient;

public sealed record RegisterPatientCommand(
    string NameAr,
    string NameEn,
    Gender Gender,
    DateTime DateOfBirth,
    string PhoneNumber,
    string NationalId,
    string? Address) : IRequest<PatientDto>;
