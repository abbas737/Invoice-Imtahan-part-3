using ASP.NET_imtahan_Project.DTO.Invoices;
using FluentValidation;

namespace ASP.NET_imtahan_Project.Validation.InvoiceValidations;

public class InvoiceFilterDtoValidator : AbstractValidator<InvoiceFilterDto>
{
    public InvoiceFilterDtoValidator()
    {
        RuleFor(x => x.Page)
    .GreaterThan(0)
    .WithMessage("Page must be greater than 0");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("PageSize must be between 1 and 100");


        RuleFor(x => x.SortOrder)
            .Must(x => x == null || x.ToLower() == "asc" || x.ToLower() == "desc")
            .WithMessage("SortOrder must be 'asc' or 'desc'");
    }
}

