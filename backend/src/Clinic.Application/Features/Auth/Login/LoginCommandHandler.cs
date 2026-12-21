using Clinic.Application.Abstractions.Persistence;
using Clinic.Application.Abstractions.Security;
using Clinic.Application.Common.Exceptions;
using MediatR;

namespace Clinic.Application.Features.Auth.Login;

public sealed class LoginCommandHandler(
    IDoctorRepository doctors,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator tokenGenerator)
    : IRequestHandler<LoginCommand, LoginResponse>
{
    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var doctor = await doctors.GetByUsernameAsync(request.Username.Trim(), cancellationToken);

        if (doctor is null || !passwordHasher.Verify(request.Password, doctor.PasswordHash))
        {
            throw new InvalidCredentialsException();
        }

        var token = tokenGenerator.Generate(doctor);

        return new LoginResponse(token.Value, token.ExpiresAt, doctor.NameAr, doctor.NameEn);
    }
}
