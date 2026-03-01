using ASP.NET_imtahan_Project.DTO.Users;
using FluentValidation;

namespace ASP.NET_imtahan_Project.Validation.AuthValidations;

public class RegisterValidator : AbstractValidator<RegisterRequestDto>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Full name is required.")
            .MaximumLength(100)
            .WithMessage("Full name cannot exceed 100 characters.");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Email format is invalid.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required.")
            .MinimumLength(6)
            .WithMessage("Password must be at least 6 characters long.");

        RuleFor(x => x.PhoneNumber)
           .NotEmpty()
           .WithMessage("PhoneNumber is required.")
           .MinimumLength(10)
           .WithMessage("PhoneNumber must be at least 10 characters long.");
    }
}