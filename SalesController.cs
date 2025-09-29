using Microsoft.AspNetCore.Mvc;
using MediatR;
using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Ambev.DeveloperEvaluation.Application.Sales.GetSale;
using Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;
using Ambev.DeveloperEvaluation.Application.Sales.DeleteSale;
using Ambev.DeveloperEvaluation.Application.Sales.GetSales;
using System.Net;

namespace Ambev.DeveloperEvaluation.WebApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class SalesController : ControllerBase
{
    private readonly IMediator _mediator;

    public SalesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtém uma lista paginada de vendas
    /// </summary>
    /// <param name="page">Número da página (começa em 1)</param>
    /// <param name="pageSize">Tamanho da página</param>
    /// <param name="customerId">ID do cliente (opcional)</param>
    /// <param name="branchId">ID da filial (opcional)</param>
    /// <param name="startDate">Data inicial (opcional)</param>
    /// <param name="endDate">Data final (opcional)</param>
    /// <param name="includeCancelled">Incluir vendas canceladas</param>
    /// <returns>Lista paginada de vendas</returns>
    [HttpGet]
    [ProducesResponseType(typeof(GetSalesResult), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetSales(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? customerId = null,
        [FromQuery] Guid? branchId = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] bool includeCancelled = false)
    {
        var command = new GetSalesCommand
        {
            Page = page,
            PageSize = pageSize,
            CustomerId = customerId,
            BranchId = branchId,
            StartDate = startDate,
            EndDate = endDate,
            IncludeCancelled = includeCancelled
        };

        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Obtém uma venda pelo ID
    /// </summary>
    /// <param name="id">ID da venda</param>
    /// <returns>Detalhes da venda</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GetSaleResult), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    public async Task<IActionResult> GetSale(Guid id)
    {
        try
        {
            var command = new GetSaleCommand(id);
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Cria uma nova venda
    /// </summary>
    /// <param name="command">Dados da venda</param>
    /// <returns>Venda criada</returns>
    [HttpPost]
    [ProducesResponseType(typeof(CreateSaleResult), (int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> CreateSale([FromBody] CreateSaleCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetSale), new { id = result.Id }, result);
    }

    /// <summary>
    /// Atualiza uma venda existente
    /// </summary>
    /// <param name="id">ID da venda</param>
    /// <param name="command">Dados atualizados da venda</param>
    /// <returns>Venda atualizada</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(UpdateSaleResult), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    public async Task<IActionResult> UpdateSale(Guid id, [FromBody] UpdateSaleCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest("ID na URL não corresponde ao ID no corpo da requisição");
        }

        try
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Cancela uma venda existente
    /// </summary>
    /// <param name="id">ID da venda</param>
    /// <returns>Resultado da operação</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(DeleteSaleResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    public async Task<IActionResult> DeleteSale(Guid id)
    {
        try
        {
            var command = new DeleteSaleCommand(id);
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
