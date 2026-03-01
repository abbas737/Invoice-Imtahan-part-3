using ASP.NET_imtahan_Project.DTO.Auth;
using FluentValidation;

namespace ASP.NET_imtahan_Project.Validation.AuthValidations;



public class ChangePasswordValidator : AbstractValidator<ChangePasswordDto>
{
    public ChangePasswordValidator()
    {
        RuleFor(x => x.OldPassword)
            .NotEmpty()
            .WithMessage("Old password is required.");

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .WithMessage("New password is required.")
            .MinimumLength(6)
            .WithMessage("New password must be at least 6 characters long.")
            .NotEqual(x => x.OldPassword)
            .WithMessage("New password must be different from old password.");

        
         RuleFor(x => x.NewPassword)
             .Matches(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d).+$")
            .WithMessage("Password must contain at least one uppercase letter, one lowercase letter, and one number.");
    }
}
