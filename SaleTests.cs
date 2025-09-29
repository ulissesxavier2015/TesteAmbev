using Ambev.DeveloperEvaluation.Domain.Entities;
using Xunit;
using System;
using System.Linq;

namespace Ambev.DeveloperEvaluation.Tests.Domain;

public class SaleTests
{
    [Fact]
    public void Sale_Constructor_ShouldInitializeCorrectly()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var branchId = Guid.NewGuid();
        
        // Act
        var sale = new Sale(customerId, "Cliente Teste", branchId, "Filial Teste");
        
        // Assert
        Assert.NotEqual(Guid.Empty, sale.Id);
        Assert.NotEmpty(sale.SaleNumber);
        Assert.Equal(customerId, sale.CustomerId);
        Assert.Equal("Cliente Teste", sale.CustomerName);
        Assert.Equal(branchId, sale.BranchId);
        Assert.Equal("Filial Teste", sale.BranchName);
        Assert.Equal(0, sale.TotalAmount);
        Assert.False(sale.IsCancelled);
        Assert.Empty(sale.Items);
        Assert.True(DateTime.UtcNow.Subtract(sale.CreatedAt).TotalSeconds < 5);
        Assert.Null(sale.UpdatedAt);
    }
    
    [Fact]
    public void AddItem_ShouldAddItemAndCalculateTotalAmount()
    {
        // Arrange
        var sale = new Sale(Guid.NewGuid(), "Cliente Teste", Guid.NewGuid(), "Filial Teste");
        var productId = Guid.NewGuid();
        
        // Act
        var item = sale.AddItem(productId, "Produto Teste", 5, 10.0m);
        
        // Assert
        Assert.Single(sale.Items);
        Assert.Equal(productId, item.ProductId);
        Assert.Equal("Produto Teste", item.ProductName);
        Assert.Equal(5, item.Quantity);
        Assert.Equal(10.0m, item.UnitPrice);
        Assert.Equal(0.10m, item.DiscountPercentage); // 10% discount for 5 items
        Assert.Equal(5.0m, item.DiscountAmount); // 10% of 50
        Assert.Equal(45.0m, item.TotalAmount); // 50 - 5
        Assert.Equal(45.0m, sale.TotalAmount);
        Assert.NotNull(sale.UpdatedAt);
    }
    
    [Fact]
    public void AddItem_WithQuantityAbove20_ShouldThrowException()
    {
        // Arrange
        var sale = new Sale(Guid.NewGuid(), "Cliente Teste", Guid.NewGuid(), "Filial Teste");
        
        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => 
            sale.AddItem(Guid.NewGuid(), "Produto Teste", 21, 10.0m));
        
        Assert.Equal("Cannot sell more than 20 identical items.", exception.Message);
    }
    
    [Theory]
    [InlineData(1, 0)] // No discount below 4 items
    [InlineData(3, 0)] // No discount below 4 items
    [InlineData(4, 0.10)] // 10% discount for 4 items
    [InlineData(9, 0.10)] // 10% discount for 9 items
    [InlineData(10, 0.20)] // 20% discount for 10 items
    [InlineData(15, 0.20)] // 20% discount for 15 items
    [InlineData(20, 0.20)] // 20% discount for 20 items
    public void AddItem_ShouldApplyCorrectDiscountBasedOnQuantity(int quantity, decimal expectedDiscountPercentage)
    {
        // Arrange
        var sale = new Sale(Guid.NewGuid(), "Cliente Teste", Guid.NewGuid(), "Filial Teste");
        
        // Act
        var item = sale.AddItem(Guid.NewGuid(), "Produto Teste", quantity, 10.0m);
        
        // Assert
        Assert.Equal(expectedDiscountPercentage, item.DiscountPercentage);
        Assert.Equal(quantity * 10.0m * expectedDiscountPercentage, item.DiscountAmount);
        Assert.Equal(quantity * 10.0m * (1 - expectedDiscountPercentage), item.TotalAmount);
    }
    
    [Fact]
    public void RemoveItem_ShouldRemoveItemAndRecalculateTotalAmount()
    {
        // Arrange
        var sale = new Sale(Guid.NewGuid(), "Cliente Teste", Guid.NewGuid(), "Filial Teste");
        var item1 = sale.AddItem(Guid.NewGuid(), "Produto 1", 5, 10.0m); // 45.0m (with 10% discount)
        var item2 = sale.AddItem(Guid.NewGuid(), "Produto 2", 3, 20.0m); // 60.0m (no discount)
        Assert.Equal(105.0m, sale.TotalAmount); // 45 + 60
        
        // Act
        sale.RemoveItem(item1.Id);
        
        // Assert
        Assert.Single(sale.Items);
        Assert.Equal(60.0m, sale.TotalAmount);
    }
    
    [Fact]
    public void RemoveItem_WithInvalidId_ShouldThrowException()
    {
        // Arrange
        var sale = new Sale(Guid.NewGuid(), "Cliente Teste", Guid.NewGuid(), "Filial Teste");
        
        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => 
            sale.RemoveItem(Guid.NewGuid()));
        
        Assert.Contains("not found in this sale", exception.Message);
    }
    
    [Fact]
    public void UpdateItemQuantity_ShouldUpdateQuantityAndRecalculateTotalAmount()
    {
        // Arrange
        var sale = new Sale(Guid.NewGuid(), "Cliente Teste", Guid.NewGuid(), "Filial Teste");
        var item = sale.AddItem(Guid.NewGuid(), "Produto Teste", 5, 10.0m); // 45.0m (with 10% discount)
        
        // Act
        sale.UpdateItemQuantity(item.Id, 12); // Should now have 20% discount
        
        // Assert
        Assert.Equal(12, sale.Items.First().Quantity);
        Assert.Equal(0.20m, sale.Items.First().DiscountPercentage);
        Assert.Equal(24.0m, sale.Items.First().DiscountAmount); // 20% of 120
        Assert.Equal(96.0m, sale.Items.First().TotalAmount); // 120 - 24
        Assert.Equal(96.0m, sale.TotalAmount);
    }
    
    [Fact]
    public void UpdateItemQuantity_WithQuantityAbove20_ShouldThrowException()
    {
        // Arrange
        var sale = new Sale(Guid.NewGuid(), "Cliente Teste", Guid.NewGuid(), "Filial Teste");
        var item = sale.AddItem(Guid.NewGuid(), "Produto Teste", 5, 10.0m);
        
        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => 
            sale.UpdateItemQuantity(item.Id, 21));
        
        Assert.Equal("Cannot sell more than 20 identical items.", exception.Message);
    }
    
    [Fact]
    public void Cancel_ShouldCancelSale()
    {
        // Arrange
        var sale = new Sale(Guid.NewGuid(), "Cliente Teste", Guid.NewGuid(), "Filial Teste");
        sale.AddItem(Guid.NewGuid(), "Produto Teste", 5, 10.0m);
        
        // Act
        sale.Cancel();
        
        // Assert
        Assert.True(sale.IsCancelled);
        Assert.NotNull(sale.UpdatedAt);
    }
    
    [Fact]
    public void Cancel_AlreadyCancelled_ShouldThrowException()
    {
        // Arrange
        var sale = new Sale(Guid.NewGuid(), "Cliente Teste", Guid.NewGuid(), "Filial Teste");
        sale.Cancel();
        
        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => sale.Cancel());
        Assert.Equal("Sale is already cancelled.", exception.Message);
    }
    
    [Fact]
    public void CancelItem_ShouldCancelItemAndRecalculateTotalAmount()
    {
        // Arrange
        var sale = new Sale(Guid.NewGuid(), "Cliente Teste", Guid.NewGuid(), "Filial Teste");
        var item1 = sale.AddItem(Guid.NewGuid(), "Produto 1", 5, 10.0m); // 45.0m (with 10% discount)
        var item2 = sale.AddItem(Guid.NewGuid(), "Produto 2", 3, 20.0m); // 60.0m (no discount)
        Assert.Equal(105.0m, sale.TotalAmount); // 45 + 60
        
        // Act
        sale.CancelItem(item1.Id);
        
        // Assert
        Assert.Equal(2, sale.Items.Count);
        Assert.True(sale.Items.First().IsCancelled);
        Assert.Equal(60.0m, sale.TotalAmount); // Only item2 is counted
    }
    
    [Fact]
    public void CancelItem_WithInvalidId_ShouldThrowException()
    {
        // Arrange
        var sale = new Sale(Guid.NewGuid(), "Cliente Teste", Guid.NewGuid(), "Filial Teste");
        
        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => 
            sale.CancelItem(Guid.NewGuid()));
        
        Assert.Contains("not found in this sale", exception.Message);
    }
    
    [Fact]
    public void CancelItem_AlreadyCancelled_ShouldThrowException()
    {
        // Arrange
        var sale = new Sale(Guid.NewGuid(), "Cliente Teste", Guid.NewGuid(), "Filial Teste");
        var item = sale.AddItem(Guid.NewGuid(), "Produto Teste", 5, 10.0m);
        sale.CancelItem(item.Id);
        
        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => 
            sale.CancelItem(item.Id));
        
        Assert.Equal("Item is already cancelled.", exception.Message);
    }
}
