using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Sales.GetSales;

/// <summary>
/// Validator for the GetSalesCommand
/// </summary>
public class GetSalesCommandValidator : AbstractValidator<GetSalesCommand>
{
    public GetSalesCommandValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0).WithMessage("Número da página deve ser maior que zero");

        RuleFor(x => x.PageSize)
            .GreaterThan(0).WithMessage("Tamanho da página deve ser maior que zero")
            .LessThanOrEqualTo(100).WithMessage("Tamanho da página não pode exceder 100 itens");

        When(x => x.StartDate.HasValue && x.EndDate.HasValue, () =>
        {
            RuleFor(x => x.StartDate)
                .LessThanOrEqualTo(x => x.EndDate)
                .WithMessage("Data inicial deve ser menor ou igual à data final");
        });
    }
}
