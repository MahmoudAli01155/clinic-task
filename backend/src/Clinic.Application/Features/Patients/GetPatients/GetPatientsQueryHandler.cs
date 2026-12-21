using Clinic.Application.Abstractions.Persistence;
using Clinic.Application.Abstractions.Security;
using MediatR;

namespace Clinic.Application.Features.Patients.GetPatients;

public sealed class GetPatientsQueryHandler(
    IPatientRepository patients,
    ICurrentUser currentUser)
    : IRequestHandler<GetPatientsQuery, IReadOnlyList<PatientDto>>
{
    public async Task<IReadOnlyList<PatientDto>> Handle(
        GetPatientsQuery request,
        CancellationToken cancellationToken)
    {
        var result = await patients.GetByDoctorAsync(currentUser.DoctorId, cancellationToken);

        return result.Select(PatientDto.From).ToList();
    }
}
