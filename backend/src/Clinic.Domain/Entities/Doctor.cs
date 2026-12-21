using Clinic.Domain.Common;

namespace Clinic.Domain.Entities;

public sealed class Doctor : SoftDeletableEntity
{
    private Doctor()
    {
    }

    public string NameAr { get; private set; } = string.Empty;

    public string NameEn { get; private set; } = string.Empty;

    public string Username { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;
}
