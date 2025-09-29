using AutoMapper;
using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Application.Sales.GetSales;

/// <summary>
/// AutoMapper profile for GetSales operations
/// </summary>
public class GetSalesProfile : Profile
{
    public GetSalesProfile()
    {
        // Map from domain entity to DTO
        CreateMap<Sale, SaleDto>()
            .ForMember(dest => dest.ItemCount, opt => opt.MapFrom(src => src.Items.Count));
    }
}
