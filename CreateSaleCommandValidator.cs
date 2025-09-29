using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Sales.CreateSale;

/// <summary>
/// Validator for the CreateSaleCommand
/// </summary>
public class CreateSaleCommandValidator : AbstractValidator<CreateSaleCommand>
{
    public CreateSaleCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty().WithMessage("ID do cliente é obrigatório");

        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("Nome do cliente é obrigatório")
            .MaximumLength(100).WithMessage("Nome do cliente não pode exceder 100 caracteres");

        RuleFor(x => x.BranchId)
            .NotEmpty().WithMessage("ID da filial é obrigatório");

        RuleFor(x => x.BranchName)
            .NotEmpty().WithMessage("Nome da filial é obrigatório")
            .MaximumLength(100).WithMessage("Nome da filial não pode exceder 100 caracteres");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("Venda deve ter pelo menos um item");

        RuleForEach(x => x.Items).SetValidator(new CreateSaleItemDtoValidator());
    }
}

/// <summary>
/// Validator for the CreateSaleItemDto
/// </summary>
public class CreateSaleItemDtoValidator : AbstractValidator<CreateSaleItemDto>
{
    public CreateSaleItemDtoValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("ID do produto é obrigatório");

        RuleFor(x => x.ProductName)
            .NotEmpty().WithMessage("Nome do produto é obrigatório")
            .MaximumLength(100).WithMessage("Nome do produto não pode exceder 100 caracteres");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantidade deve ser maior que zero")
            .LessThanOrEqualTo(20).WithMessage("Não é possível vender mais de 20 itens idênticos");

        RuleFor(x => x.UnitPrice)
            .GreaterThan(0).WithMessage("Preço unitário deve ser maior que zero");
    }
}
