using MediatR;

namespace Clinic.Application.Features.Patients.DeletePatient;

public sealed record DeletePatientCommand(Guid Id) : IRequest;
