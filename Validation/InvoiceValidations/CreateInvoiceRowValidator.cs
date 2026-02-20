using ASP.NET_imtahan_Project.DTO.InvoiceRows;
using FluentValidation;

namespace ASP.NET_imtahan_Project.Validation.InvoiceValidations;

public class CreateInvoiceRowDtoValidator : AbstractValidator<CreateInvoiceRowDto>
{
    public CreateInvoiceRowDtoValidator()
    {
        RuleFor(x => x.Service)
            .NotEmpty().WithMessage("Service is required")
            .MaximumLength(150).WithMessage("Service cannot exceed 150 characters");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than 0");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be greater than 0");
        
    }
}

