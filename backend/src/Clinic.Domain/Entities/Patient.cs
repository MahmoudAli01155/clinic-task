using Clinic.Domain.Common;
using Clinic.Domain.Enums;

namespace Clinic.Domain.Entities;

public sealed class Patient : SoftDeletableEntity
{
    private Patient()
    {
    }

    public Patient(
        Guid doctorId,
        string nameAr,
        string nameEn,
        Gender gender,
        DateTime dateOfBirth,
        string phoneNumber,
        string nationalId,
        string? address)
    {
        DoctorId = doctorId;
        NameAr = nameAr;
        NameEn = nameEn;
        Gender = gender;
        DateOfBirth = dateOfBirth.Date;
        PhoneNumber = phoneNumber;
        NationalId = nationalId;
        Address = address;
    }

    public Guid DoctorId { get; private set; }

    public string NameAr { get; private set; } = string.Empty;

    public string NameEn { get; private set; } = string.Empty;

    public Gender Gender { get; private set; }

    public DateTime DateOfBirth { get; private set; }

    public string PhoneNumber { get; private set; } = string.Empty;

    public string NationalId { get; private set; } = string.Empty;

    public string? Address { get; private set; }
}
