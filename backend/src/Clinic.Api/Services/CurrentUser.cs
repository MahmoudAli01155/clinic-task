using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Clinic.Application.Abstractions.Security;

namespace Clinic.Api.Services;

public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public Guid DoctorId
    {
        get
        {
            var user = httpContextAccessor.HttpContext?.User;
            var value = user?.FindFirstValue(JwtRegisteredClaimNames.Sub)
                        ?? user?.FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(value, out var id)
                ? id
                : throw new UnauthorizedAccessException("The current user is not authenticated.");
        }
    }
}
