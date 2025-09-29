using AutoMapper;
using MediatR;
using FluentValidation;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.Events;
using Microsoft.Extensions.Logging;

namespace Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;

/// <summary>
/// Handler for processing UpdateSaleCommand requests
/// </summary>
public class UpdateSaleHandler : IRequestHandler<UpdateSaleCommand, UpdateSaleResult>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateSaleHandler> _logger;

    /// <summary>
    /// Initializes a new instance of UpdateSaleHandler
    /// </summary>
    /// <param name="saleRepository">The sale repository</param>
    /// <param name="mapper">The AutoMapper instance</param>
    /// <param name="logger">The logger</param>
    public UpdateSaleHandler(ISaleRepository saleRepository, IMapper mapper, ILogger<UpdateSaleHandler> logger)
    {
        _saleRepository = saleRepository;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Handles the UpdateSaleCommand request
    /// </summary>
    /// <param name="command">The UpdateSale command</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated sale details</returns>
    public async Task<UpdateSaleResult> Handle(UpdateSaleCommand command, CancellationToken cancellationToken)
    {
        var validator = new UpdateSaleCommandValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var sale = await _saleRepository.GetByIdAsync(command.Id, cancellationToken);
        
        if (sale == null)
            throw new KeyNotFoundException($"Sale with ID {command.Id} not found");

        // Update sale properties
        sale.UpdateCustomerInfo(command.CustomerId, command.CustomerName);
        sale.UpdateBranchInfo(command.BranchId, command.BranchName);

        // Process items
        var existingItemIds = sale.Items.Select(i => i.Id).ToList();
        var commandItemIds = command.Items.Where(i => i.Id.HasValue).Select(i => i.Id.Value).ToList();

        // Remove items that are not in the command
        foreach (var itemId in existingItemIds.Except(commandItemIds))
        {
            sale.RemoveItem(itemId);
        }

        // Update existing items and add new ones
        foreach (var itemDto in command.Items)
        {
            if (itemDto.Id.HasValue && existingItemIds.Contains(itemDto.Id.Value))
            {
                // Update existing item
                sale.UpdateItem(itemDto.Id.Value, itemDto.ProductId, itemDto.ProductName, itemDto.Quantity, itemDto.UnitPrice);
            }
            else
            {
                // Add new item
                sale.AddItem(itemDto.ProductId, itemDto.ProductName, itemDto.Quantity, itemDto.UnitPrice);
            }
        }

        // Save the updated sale
        var updatedSale = await _saleRepository.UpdateAsync(sale, cancellationToken);

        // Log the event (as a substitute for actual event publishing)
        var saleModifiedEvent = new SaleModifiedEvent(updatedSale);
        _logger.LogInformation("Sale updated: {SaleNumber} with total amount {TotalAmount}",
            saleModifiedEvent.SaleNumber, saleModifiedEvent.TotalAmount);

        // Map and return the result
        var result = _mapper.Map<UpdateSaleResult>(updatedSale);
        return result;
    }
}
