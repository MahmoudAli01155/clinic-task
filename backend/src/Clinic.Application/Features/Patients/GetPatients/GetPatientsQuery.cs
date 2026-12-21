using MediatR;

namespace Clinic.Application.Features.Patients.GetPatients;

public sealed record GetPatientsQuery : IRequest<IReadOnlyList<PatientDto>>;
