using AutoMapper;
using MediatR;
using FluentValidation;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace Ambev.DeveloperEvaluation.Application.Sales.GetSales;

/// <summary>
/// Handler for processing GetSalesCommand requests
/// </summary>
public class GetSalesHandler : IRequestHandler<GetSalesCommand, GetSalesResult>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<GetSalesHandler> _logger;

    /// <summary>
    /// Initializes a new instance of GetSalesHandler
    /// </summary>
    /// <param name="saleRepository">The sale repository</param>
    /// <param name="mapper">The AutoMapper instance</param>
    /// <param name="logger">The logger</param>
    public GetSalesHandler(ISaleRepository saleRepository, IMapper mapper, ILogger<GetSalesHandler> logger)
    {
        _saleRepository = saleRepository;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Handles the GetSalesCommand request
    /// </summary>
    /// <param name="command">The GetSales command</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The list of sales</returns>
    public async Task<GetSalesResult> Handle(GetSalesCommand command, CancellationToken cancellationToken)
    {
        var validator = new GetSalesCommandValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        // Apply filters based on command parameters
        var (sales, totalCount) = await GetFilteredSalesAsync(command, cancellationToken);

        // Calculate pagination
        int totalPages = (int)Math.Ceiling(totalCount / (double)command.PageSize);

        // Map to DTOs
        var saleDtos = _mapper.Map<List<SaleDto>>(sales);

        _logger.LogInformation("Retrieved {Count} sales (page {Page} of {TotalPages})", 
            saleDtos.Count, command.Page, totalPages);

        return new GetSalesResult
        {
            Sales = saleDtos,
            TotalItems = totalCount,
            CurrentPage = command.Page,
            TotalPages = totalPages
        };
    }

    private async Task<(IEnumerable<Domain.Entities.Sale> Sales, int TotalCount)> GetFilteredSalesAsync(
        GetSalesCommand command, CancellationToken cancellationToken)
    {
        // Apply different filters based on command parameters
        if (command.CustomerId.HasValue)
        {
            return await _saleRepository.GetByCustomerIdAsync(
                command.CustomerId.Value, command.Page, command.PageSize, cancellationToken);
        }
        else if (command.BranchId.HasValue)
        {
            return await _saleRepository.GetByBranchIdAsync(
                command.BranchId.Value, command.Page, command.PageSize, cancellationToken);
        }
        else if (command.StartDate.HasValue && command.EndDate.HasValue)
        {
            return await _saleRepository.GetByDateRangeAsync(
                command.StartDate.Value, command.EndDate.Value, command.Page, command.PageSize, cancellationToken);
        }
        else
        {
            return await _saleRepository.GetAllAsync(command.Page, command.PageSize, cancellationToken);
        }
    }
}
