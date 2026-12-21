using Clinic.Application.Abstractions.Persistence;
using Clinic.Application.Abstractions.Security;
using Clinic.Application.Common.Exceptions;
using MediatR;

namespace Clinic.Application.Features.Patients.DeletePatient;

public sealed class DeletePatientCommandHandler(
    IPatientRepository patients,
    ICurrentUser currentUser)
    : IRequestHandler<DeletePatientCommand>
{
    public async Task Handle(DeletePatientCommand request, CancellationToken cancellationToken)
    {
        var patient = await patients.GetByIdAsync(request.Id, currentUser.DoctorId, cancellationToken)
            ?? throw new NotFoundException("Patient was not found.");

        patient.MarkAsDeleted();

        await patients.SaveDeletionAsync(patient, cancellationToken);
    }
}
