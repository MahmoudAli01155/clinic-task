using Clinic.Application.Abstractions.Persistence;
using Clinic.Application.Abstractions.Security;
using Clinic.Application.Common.Exceptions;
using Clinic.Domain.Entities;
using MediatR;

namespace Clinic.Application.Features.Patients.RegisterPatient;

public sealed class RegisterPatientCommandHandler(
    IPatientRepository patients,
    ICurrentUser currentUser)
    : IRequestHandler<RegisterPatientCommand, PatientDto>
{
    public async Task<PatientDto> Handle(RegisterPatientCommand request, CancellationToken cancellationToken)
    {
        var nationalId = request.NationalId.Trim();

        if (await patients.NationalIdExistsAsync(nationalId, cancellationToken))
        {
            throw new ConflictException("A patient with this national id is already registered.");
        }

        var patient = new Patient(
            currentUser.DoctorId,
            request.NameAr.Trim(),
            request.NameEn.Trim(),
            request.Gender,
            request.DateOfBirth,
            request.PhoneNumber.Trim(),
            nationalId,
            string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim());

        await patients.AddAsync(patient, cancellationToken);

        return PatientDto.From(patient);
    }
}
