using Ambev.DeveloperEvaluation.Application.Sales.DeleteSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Ambev.DeveloperEvaluation.Tests.Application.Sales;

public class DeleteSaleHandlerTests
{
    private readonly Mock<ISaleRepository> _mockRepository;
    private readonly Mock<ILogger<DeleteSaleHandler>> _mockLogger;
    private readonly DeleteSaleHandler _handler;

    public DeleteSaleHandlerTests()
    {
        _mockRepository = new Mock<ISaleRepository>();
        _mockLogger = new Mock<ILogger<DeleteSaleHandler>>();
        _handler = new DeleteSaleHandler(_mockRepository.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task Handle_ExistingSale_ShouldCancelSaleAndReturnSuccessResponse()
    {
        // Arrange
        var saleId = Guid.NewGuid();
        var command = new DeleteSaleCommand(saleId);

        var sale = new Sale(Guid.NewGuid(), "Cliente Teste", Guid.NewGuid(), "Filial Teste");
        sale.Id = saleId;
        sale.AddItem(Guid.NewGuid(), "Produto Teste", 5, 10.0m);

        _mockRepository.Setup(r => r.GetByIdAsync(saleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(sale);
        
        _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<Sale>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(sale);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(saleId, result.Id);
        Assert.Equal(sale.SaleNumber, result.SaleNumber);
        Assert.Contains("cancelled successfully", result.Message);
        
        _mockRepository.Verify(r => r.GetByIdAsync(saleId, It.IsAny<CancellationToken>()), Times.Once);
        _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<Sale>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_NonExistingSale_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        var saleId = Guid.NewGuid();
        var command = new DeleteSaleCommand(saleId);

        _mockRepository.Setup(r => r.GetByIdAsync(saleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Sale)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() => 
            _handler.Handle(command, CancellationToken.None));

        Assert.Contains($"Sale with ID {saleId} not found", exception.Message);
        _mockRepository.Verify(r => r.GetByIdAsync(saleId, It.IsAny<CancellationToken>()), Times.Once);
        _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<Sale>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
