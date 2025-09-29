using Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Ambev.DeveloperEvaluation.Tests.Application.Sales;

public class UpdateSaleHandlerTests
{
    private readonly Mock<ISaleRepository> _mockRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ILogger<UpdateSaleHandler>> _mockLogger;
    private readonly UpdateSaleHandler _handler;

    public UpdateSaleHandlerTests()
    {
        _mockRepository = new Mock<ISaleRepository>();
        _mockMapper = new Mock<IMapper>();
        _mockLogger = new Mock<ILogger<UpdateSaleHandler>>();
        _handler = new UpdateSaleHandler(_mockRepository.Object, _mockMapper.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_ShouldUpdateSaleAndReturnResult()
    {
        // Arrange
        var saleId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var branchId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        
        var command = new UpdateSaleCommand
        {
            Id = saleId,
            CustomerId = customerId,
            CustomerName = "Cliente Atualizado",
            BranchId = branchId,
            BranchName = "Filial Atualizada",
            Items = new List<UpdateSaleItemDto>
            {
                new UpdateSaleItemDto
                {
                    Id = Guid.NewGuid(),
                    ProductId = productId,
                    ProductName = "Produto Atualizado",
                    Quantity = 8,
                    UnitPrice = 15.0m
                }
            }
        };

        var existingSale = new Sale(Guid.NewGuid(), "Cliente Original", Guid.NewGuid(), "Filial Original");
        existingSale.Id = saleId;
        var existingItem = existingSale.AddItem(Guid.NewGuid(), "Produto Original", 5, 10.0m);
        existingItem.Id = command.Items[0].Id.Value;

        var updatedSale = new Sale(customerId, "Cliente Atualizado", branchId, "Filial Atualizada");
        updatedSale.Id = saleId;
        updatedSale.AddItem(productId, "Produto Atualizado", 8, 15.0m);

        var expectedResult = new UpdateSaleResult
        {
            Id = updatedSale.Id,
            SaleNumber = updatedSale.SaleNumber,
            CustomerId = updatedSale.CustomerId,
            CustomerName = updatedSale.CustomerName,
            BranchId = updatedSale.BranchId,
            BranchName = updatedSale.BranchName,
            TotalAmount = updatedSale.TotalAmount
        };

        _mockRepository.Setup(r => r.GetByIdAsync(saleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingSale);
        
        _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<Sale>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedSale);

        _mockMapper.Setup(m => m.Map<UpdateSaleResult>(It.IsAny<Sale>()))
            .Returns(expectedResult);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal(expectedResult, result);
        _mockRepository.Verify(r => r.GetByIdAsync(saleId, It.IsAny<CancellationToken>()), Times.Once);
        _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<Sale>(), It.IsAny<CancellationToken>()), Times.Once);
        _mockMapper.Verify(m => m.Map<UpdateSaleResult>(It.IsAny<Sale>()), Times.Once);
    }

    [Fact]
    public async Task Handle_NonExistingSale_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        var saleId = Guid.NewGuid();
        var command = new UpdateSaleCommand
        {
            Id = saleId,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Cliente Teste",
            BranchId = Guid.NewGuid(),
            BranchName = "Filial Teste",
            Items = new List<UpdateSaleItemDto>
            {
                new UpdateSaleItemDto
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Produto Teste",
                    Quantity = 5,
                    UnitPrice = 10.0m
                }
            }
        };

        _mockRepository.Setup(r => r.GetByIdAsync(saleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Sale)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() => 
            _handler.Handle(command, CancellationToken.None));

        Assert.Contains($"Sale with ID {saleId} not found", exception.Message);
        _mockRepository.Verify(r => r.GetByIdAsync(saleId, It.IsAny<CancellationToken>()), Times.Once);
        _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<Sale>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_InvalidCommand_ShouldThrowValidationException()
    {
        // Arrange
        var command = new UpdateSaleCommand(); // Empty command will fail validation

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _mockRepository.Verify(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<Sale>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
