using MediatR;

namespace Clinic.Application.Features.Auth.Login;

public sealed record LoginCommand(string Username, string Password) : IRequest<LoginResponse>;

public sealed record LoginResponse(
    string Token,
    DateTime ExpiresAt,
    string DoctorNameAr,
    string DoctorNameEn);
