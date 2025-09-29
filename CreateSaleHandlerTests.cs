using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Ambev.DeveloperEvaluation.Tests.Application.Sales;

public class CreateSaleHandlerTests
{
    private readonly Mock<ISaleRepository> _mockRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ILogger<CreateSaleHandler>> _mockLogger;
    private readonly CreateSaleHandler _handler;

    public CreateSaleHandlerTests()
    {
        _mockRepository = new Mock<ISaleRepository>();
        _mockMapper = new Mock<IMapper>();
        _mockLogger = new Mock<ILogger<CreateSaleHandler>>();
        _handler = new CreateSaleHandler(_mockRepository.Object, _mockMapper.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_ShouldCreateSaleAndReturnResult()
    {
        // Arrange
        var command = new CreateSaleCommand
        {
            CustomerId = Guid.NewGuid(),
            CustomerName = "Cliente Teste",
            BranchId = Guid.NewGuid(),
            BranchName = "Filial Teste",
            Items = new List<CreateSaleItemDto>
            {
                new CreateSaleItemDto
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Produto Teste",
                    Quantity = 5,
                    UnitPrice = 10.0m
                }
            }
        };

        var createdSale = new Sale(command.CustomerId, command.CustomerName, command.BranchId, command.BranchName);
        createdSale.AddItem(command.Items[0].ProductId, command.Items[0].ProductName, command.Items[0].Quantity, command.Items[0].UnitPrice);

        var expectedResult = new CreateSaleResult
        {
            Id = createdSale.Id,
            SaleNumber = createdSale.SaleNumber,
            CustomerId = createdSale.CustomerId,
            CustomerName = createdSale.CustomerName,
            BranchId = createdSale.BranchId,
            BranchName = createdSale.BranchName,
            TotalAmount = createdSale.TotalAmount
        };

        _mockRepository.Setup(r => r.CreateAsync(It.IsAny<Sale>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdSale);

        _mockMapper.Setup(m => m.Map<CreateSaleResult>(It.IsAny<Sale>()))
            .Returns(expectedResult);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal(expectedResult, result);
        _mockRepository.Verify(r => r.CreateAsync(It.IsAny<Sale>(), It.IsAny<CancellationToken>()), Times.Once);
        _mockMapper.Verify(m => m.Map<CreateSaleResult>(It.IsAny<Sale>()), Times.Once);
    }

    [Fact]
    public async Task Handle_InvalidCommand_ShouldThrowValidationException()
    {
        // Arrange
        var command = new CreateSaleCommand(); // Empty command will fail validation

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockRepository.Verify(r => r.CreateAsync(It.IsAny<Sale>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
