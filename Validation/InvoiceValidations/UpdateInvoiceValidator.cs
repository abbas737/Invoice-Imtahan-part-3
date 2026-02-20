using ASP.NET_imtahan_Project.DTO.Invoices;
using FluentValidation;

namespace ASP.NET_imtahan_Project.Validation.InvoiceValidations;

public class UpdateInvoiceDtoValidator : AbstractValidator<UpdateInvoiceDto>
{
    public UpdateInvoiceDtoValidator()
    {
        RuleFor(x => x.StartDate)
            .LessThan(x => x.EndDate);

        RuleForEach(x => x.Rows)
            .SetValidator(new CreateInvoiceRowDtoValidator());

        RuleFor(x => x.Comment)
            .NotEmpty().WithMessage("Comment is required")
            .MaximumLength(150).WithMessage("Comment cannot exceed 150 characters");
    }
}
