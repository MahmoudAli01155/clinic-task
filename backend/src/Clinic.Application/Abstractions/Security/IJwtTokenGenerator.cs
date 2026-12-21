using Clinic.Domain.Entities;

namespace Clinic.Application.Abstractions.Security;

public interface IJwtTokenGenerator
{
    AccessToken Generate(Doctor doctor);
}

public sealed record AccessToken(string Value, DateTime ExpiresAt);
