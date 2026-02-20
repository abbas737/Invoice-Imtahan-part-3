using ASP.NET_imtahan_Project.DTO.Customers;
using FluentValidation;

namespace ASP.NET_imtahan_Project.Validation.CustomerValidations;

public class CustomerFilterDtoValidator : AbstractValidator<CustomerFilterDto>
{
    public CustomerFilterDtoValidator()
    {
        
        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Page must be greater than 0");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("PageSize must be between 1 and 100");

       
        RuleFor(x => x.Name)
            .MaximumLength(100)
            .WithMessage("Name filter cannot exceed 100 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Name));

        RuleFor(x => x.Email)
            .EmailAddress()
            .WithMessage("Email filter format is invalid")
            .When(x => !string.IsNullOrWhiteSpace(x.Email));

      
        RuleFor(x => x.SortOrder)
            .Must(x => x == null || x.ToLower() == "asc" || x.ToLower() == "desc")
            .WithMessage("SortOrder must be 'asc' or 'desc'");

        RuleFor(x => x.SortBy)
            .Must(x => x == null ||
                       x.ToLower() == "name" ||
                       x.ToLower() == "email" ||
                       x.ToLower() == "createdat")
            .WithMessage("SortBy must be 'name', 'email', or 'createdAt'");
    }
}
