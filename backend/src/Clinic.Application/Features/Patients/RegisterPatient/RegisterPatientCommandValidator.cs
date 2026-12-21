using FluentValidation;

namespace Clinic.Application.Features.Patients.RegisterPatient;

public sealed class RegisterPatientCommandValidator : AbstractValidator<RegisterPatientCommand>
{
    private const string ArabicNamePattern = @"^[\u0621-\u064A]+(?: [\u0621-\u064A]+)*$";
    private const string EnglishNamePattern = @"^[A-Za-z]+(?:[ '.-][A-Za-z]+)*$";

    public RegisterPatientCommandValidator()
    {
        RuleFor(command => command.NameAr)
            .NotEmpty()
            .MaximumLength(100)
            .Matches(ArabicNamePattern).WithMessage("'Arabic name' must contain Arabic letters only.");

        RuleFor(command => command.NameEn)
            .NotEmpty()
            .MaximumLength(100)
            .Matches(EnglishNamePattern).WithMessage("'English name' must contain English letters only.");

        RuleFor(command => command.Gender)
            .IsInEnum();

        RuleFor(command => command.DateOfBirth)
            .Must(date => date.Date <= DateTime.UtcNow.Date)
            .WithMessage("'Date of birth' cannot be in the future.")
            .Must(date => date.Year >= 1900)
            .WithMessage("'Date of birth' is not valid.");

        RuleFor(command => command.PhoneNumber)
            .NotEmpty()
            .Matches(@"^\+?\d{8,15}$").WithMessage("'Phone number' must contain 8 to 15 digits.");

        RuleFor(command => command.NationalId)
            .NotEmpty()
            .Matches(@"^\d{14}$").WithMessage("'National id' must be exactly 14 digits.");

        RuleFor(command => command.Address)
            .MaximumLength(250);
    }
}
