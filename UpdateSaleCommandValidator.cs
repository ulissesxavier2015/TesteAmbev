using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;

/// <summary>
/// Validator for the UpdateSaleCommand
/// </summary>
public class UpdateSaleCommandValidator : AbstractValidator<UpdateSaleCommand>
{
    public UpdateSaleCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID da venda é obrigatório");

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

        RuleForEach(x => x.Items).SetValidator(new UpdateSaleItemDtoValidator());
    }
}

/// <summary>
/// Validator for the UpdateSaleItemDto
/// </summary>
public class UpdateSaleItemDtoValidator : AbstractValidator<UpdateSaleItemDto>
{
    public UpdateSaleItemDtoValidator()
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
