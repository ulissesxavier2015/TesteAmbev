using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Domain.Validation;

/// <summary>
/// Validator for the Sale entity
/// </summary>
public class SaleValidator : AbstractValidator<Sale>
{
    public SaleValidator()
    {
        RuleFor(x => x.SaleNumber)
            .NotEmpty().WithMessage("Número da venda é obrigatório")
            .MaximumLength(50).WithMessage("Número da venda não pode exceder 50 caracteres");

        RuleFor(x => x.SaleDate)
            .NotEmpty().WithMessage("Data da venda é obrigatória")
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Data da venda não pode ser futura");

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
    }
}
