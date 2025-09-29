using Ambev.DeveloperEvaluation.Application.Sales.GetSales;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Ambev.DeveloperEvaluation.Tests.Application.Sales;

public class GetSalesHandlerTests
{
    private readonly Mock<ISaleRepository> _mockRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ILogger<GetSalesHandler>> _mockLogger;
    private readonly GetSalesHandler _handler;

    public GetSalesHandlerTests()
    {
        _mockRepository = new Mock<ISaleRepository>();
        _mockMapper = new Mock<IMapper>();
        _mockLogger = new Mock<ILogger<GetSalesHandler>>();
        _handler = new GetSalesHandler(_mockRepository.Object, _mockMapper.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_ShouldReturnPaginatedResults()
    {
        // Arrange
        var command = new GetSalesCommand
        {
            Page = 1,
            PageSize = 10
        };

        var sales = new List<Sale>
        {
            new Sale(Guid.NewGuid(), "Cliente 1", Guid.NewGuid(), "Filial 1"),
            new Sale(Guid.NewGuid(), "Cliente 2", Guid.NewGuid(), "Filial 2")
        };
        
        var totalCount = 2;

        var saleDtos = sales.Select(s => new SaleDto
        {
            Id = s.Id,
            SaleNumber = s.SaleNumber,
            CustomerId = s.CustomerId,
            CustomerName = s.CustomerName,
            BranchId = s.BranchId,
            BranchName = s.BranchName,
            TotalAmount = s.TotalAmount,
            IsCancelled = s.IsCancelled,
            ItemCount = 0
        }).ToList();

        _mockRepository.Setup(r => r.GetAllAsync(command.Page, command.PageSize, It.IsAny<CancellationToken>()))
            .ReturnsAsync((sales, totalCount));

        _mockMapper.Setup(m => m.Map<List<SaleDto>>(It.IsAny<List<Sale>>()))
            .Returns(saleDtos);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal(saleDtos.Count, result.Sales.Count);
        Assert.Equal(totalCount, result.TotalItems);
        Assert.Equal(command.Page, result.CurrentPage);
        Assert.Equal(1, result.TotalPages); // 2 items with page size 10 = 1 page
        
        _mockRepository.Verify(r => r.GetAllAsync(command.Page, command.PageSize, It.IsAny<CancellationToken>()), Times.Once);
        _mockMapper.Verify(m => m.Map<List<SaleDto>>(It.IsAny<List<Sale>>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithCustomerIdFilter_ShouldUseCorrectRepositoryMethod()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var command = new GetSalesCommand
        {
            Page = 1,
            PageSize = 10,
            CustomerId = customerId
        };

        var sales = new List<Sale>
        {
            new Sale(customerId, "Cliente Teste", Guid.NewGuid(), "Filial 1")
        };
        
        var totalCount = 1;

        var saleDtos = sales.Select(s => new SaleDto
        {
            Id = s.Id,
            SaleNumber = s.SaleNumber,
            CustomerId = s.CustomerId,
            CustomerName = s.CustomerName,
            BranchId = s.BranchId,
            BranchName = s.BranchName,
            TotalAmount = s.TotalAmount,
            IsCancelled = s.IsCancelled,
            ItemCount = 0
        }).ToList();

        _mockRepository.Setup(r => r.GetByCustomerIdAsync(customerId, command.Page, command.PageSize, It.IsAny<CancellationToken>()))
            .ReturnsAsync((sales, totalCount));

        _mockMapper.Setup(m => m.Map<List<SaleDto>>(It.IsAny<List<Sale>>()))
            .Returns(saleDtos);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Single(result.Sales);
        Assert.Equal(totalCount, result.TotalItems);
        
        _mockRepository.Verify(r => r.GetByCustomerIdAsync(customerId, command.Page, command.PageSize, It.IsAny<CancellationToken>()), Times.Once);
        _mockRepository.Verify(r => r.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_InvalidCommand_ShouldThrowValidationException()
    {
        // Arrange
        var command = new GetSalesCommand
        {
            Page = 0, // Invalid page number
            PageSize = 10
        };

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockRepository.Verify(r => r.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
