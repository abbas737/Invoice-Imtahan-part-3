using ASP.NET_imtahan_Project.DTO.Invoices;
using FluentValidation;

namespace ASP.NET_imtahan_Project.Validation.InvoiceValidations;

public class CreateInvoiceDtoValidator : AbstractValidator<CreateInvoiceDto>
{
    public CreateInvoiceDtoValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty();

        RuleFor(x => x.StartDate)
            .LessThan(x => x.EndDate)
            .WithMessage("StartDate must be before EndDate");

        RuleFor(x => x.Rows)
            .NotEmpty()
            .WithMessage("Invoice must contain at least one row");

        RuleForEach(x => x.Rows)
            .SetValidator(new CreateInvoiceRowDtoValidator());
        
        RuleFor(x => x.Comment)
            .NotEmpty().WithMessage("Comment is required")
            .MaximumLength(150).WithMessage("Comment cannot exceed 150 characters");
    }
}
