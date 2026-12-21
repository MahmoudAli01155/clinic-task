using FluentValidation;

namespace Clinic.Application.Features.Auth.Login;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(command => command.Username)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(command => command.Password)
            .NotEmpty()
            .MaximumLength(128);
    }
}
