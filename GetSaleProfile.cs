using AutoMapper;
using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Application.Sales.GetSale;

/// <summary>
/// AutoMapper profile for GetSale operations
/// </summary>
public class GetSaleProfile : Profile
{
    public GetSaleProfile()
    {
        // Map from domain entity to result
        CreateMap<Sale, GetSaleResult>();
        
        // Map from domain entity to DTO
        CreateMap<SaleItem, SaleItemDto>();
    }
}
