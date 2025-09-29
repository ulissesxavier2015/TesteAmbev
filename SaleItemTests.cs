using Ambev.DeveloperEvaluation.Domain.Entities;
using Xunit;
using System;

namespace Ambev.DeveloperEvaluation.Tests.Domain;

public class SaleItemTests
{
    [Fact]
    public void Constructor_ShouldInitializeCorrectly()
    {
        // Arrange
        var saleId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        
        // Act
        var item = new SaleItem(saleId, productId, "Produto Teste", 5, 10.0m);
        
        // Assert
        Assert.NotEqual(Guid.Empty, item.Id);
        Assert.Equal(saleId, item.SaleId);
        Assert.Equal(productId, item.ProductId);
        Assert.Equal("Produto Teste", item.ProductName);
        Assert.Equal(5, item.Quantity);
        Assert.Equal(10.0m, item.UnitPrice);
        Assert.Equal(0.10m, item.DiscountPercentage); // 10% discount for 5 items
        Assert.Equal(5.0m, item.DiscountAmount); // 10% of 50
        Assert.Equal(45.0m, item.TotalAmount); // 50 - 5
        Assert.False(item.IsCancelled);
    }
    
    [Fact]
    public void Constructor_WithZeroQuantity_ShouldThrowException()
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            new SaleItem(Guid.NewGuid(), Guid.NewGuid(), "Produto Teste", 0, 10.0m));
        
        Assert.Equal("Quantity must be greater than zero. (Parameter 'quantity')", exception.Message);
    }
    
    [Fact]
    public void Constructor_WithNegativeQuantity_ShouldThrowException()
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            new SaleItem(Guid.NewGuid(), Guid.NewGuid(), "Produto Teste", -1, 10.0m));
        
        Assert.Equal("Quantity must be greater than zero. (Parameter 'quantity')", exception.Message);
    }
    
    [Fact]
    public void Constructor_WithQuantityAbove20_ShouldThrowException()
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            new SaleItem(Guid.NewGuid(), Guid.NewGuid(), "Produto Teste", 21, 10.0m));
        
        Assert.Equal("Cannot sell more than 20 identical items. (Parameter 'quantity')", exception.Message);
    }
    
    [Fact]
    public void Constructor_WithZeroUnitPrice_ShouldThrowException()
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            new SaleItem(Guid.NewGuid(), Guid.NewGuid(), "Produto Teste", 5, 0m));
        
        Assert.Equal("Unit price must be greater than zero. (Parameter 'unitPrice')", exception.Message);
    }
    
    [Fact]
    public void Constructor_WithNegativeUnitPrice_ShouldThrowException()
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            new SaleItem(Guid.NewGuid(), Guid.NewGuid(), "Produto Teste", 5, -1m));
        
        Assert.Equal("Unit price must be greater than zero. (Parameter 'unitPrice')", exception.Message);
    }
    
    [Fact]
    public void Constructor_WithNullProductName_ShouldThrowException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentNullException>(() => 
            new SaleItem(Guid.NewGuid(), Guid.NewGuid(), null!, 5, 10.0m));
    }
    
    [Theory]
    [InlineData(1, 0)] // No discount below 4 items
    [InlineData(3, 0)] // No discount below 4 items
    [InlineData(4, 0.10)] // 10% discount for 4 items
    [InlineData(9, 0.10)] // 10% discount for 9 items
    [InlineData(10, 0.20)] // 20% discount for 10 items
    [InlineData(15, 0.20)] // 20% discount for 15 items
    [InlineData(20, 0.20)] // 20% discount for 20 items
    public void Constructor_ShouldApplyCorrectDiscountBasedOnQuantity(int quantity, decimal expectedDiscountPercentage)
    {
        // Arrange & Act
        var item = new SaleItem(Guid.NewGuid(), Guid.NewGuid(), "Produto Teste", quantity, 10.0m);
        
        // Assert
        Assert.Equal(expectedDiscountPercentage, item.DiscountPercentage);
        Assert.Equal(quantity * 10.0m * expectedDiscountPercentage, item.DiscountAmount);
        Assert.Equal(quantity * 10.0m * (1 - expectedDiscountPercentage), item.TotalAmount);
    }
    
    [Fact]
    public void UpdateQuantity_ShouldUpdateQuantityAndRecalculateDiscount()
    {
        // Arrange
        var item = new SaleItem(Guid.NewGuid(), Guid.NewGuid(), "Produto Teste", 5, 10.0m);
        Assert.Equal(0.10m, item.DiscountPercentage); // 10% discount for 5 items
        
        // Act
        item.UpdateQuantity(12);
        
        // Assert
        Assert.Equal(12, item.Quantity);
        Assert.Equal(0.20m, item.DiscountPercentage); // 20% discount for 12 items
        Assert.Equal(24.0m, item.DiscountAmount); // 20% of 120
        Assert.Equal(96.0m, item.TotalAmount); // 120 - 24
    }
    
    [Fact]
    public void UpdateQuantity_WithZeroQuantity_ShouldThrowException()
    {
        // Arrange
        var item = new SaleItem(Guid.NewGuid(), Guid.NewGuid(), "Produto Teste", 5, 10.0m);
        
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => item.UpdateQuantity(0));
        Assert.Equal("Quantity must be greater than zero. (Parameter 'newQuantity')", exception.Message);
    }
    
    [Fact]
    public void UpdateQuantity_WithQuantityAbove20_ShouldThrowException()
    {
        // Arrange
        var item = new SaleItem(Guid.NewGuid(), Guid.NewGuid(), "Produto Teste", 5, 10.0m);
        
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => item.UpdateQuantity(21));
        Assert.Equal("Cannot sell more than 20 identical items. (Parameter 'newQuantity')", exception.Message);
    }
    
    [Fact]
    public void Cancel_ShouldCancelItem()
    {
        // Arrange
        var item = new SaleItem(Guid.NewGuid(), Guid.NewGuid(), "Produto Teste", 5, 10.0m);
        Assert.False(item.IsCancelled);
        
        // Act
        item.Cancel();
        
        // Assert
        Assert.True(item.IsCancelled);
    }
}
