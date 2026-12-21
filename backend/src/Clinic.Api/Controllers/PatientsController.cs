using Clinic.Application.Features.Patients;
using Clinic.Application.Features.Patients.DeletePatient;
using Clinic.Application.Features.Patients.GetPatients;
using Clinic.Application.Features.Patients.RegisterPatient;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/patients")]
public sealed class PatientsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PatientDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await sender.Send(new GetPatientsQuery(), cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<PatientDto>> Register(
        RegisterPatientCommand command,
        CancellationToken cancellationToken)
    {
        var patient = await sender.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetAll), new { id = patient.Id }, patient);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await sender.Send(new DeletePatientCommand(id), cancellationToken);

        return NoContent();
    }
}
