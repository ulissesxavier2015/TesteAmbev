using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Ambev.DeveloperEvaluation.Tests.Integration;

public class SaleRepositoryTests
{
    private readonly DbContextOptions<DefaultContext> _dbContextOptions;
    private readonly Mock<ILogger<SaleRepository>> _mockLogger;

    public SaleRepositoryTests()
    {
        _dbContextOptions = new DbContextOptionsBuilder<DefaultContext>()
            .UseInMemoryDatabase(databaseName: $"SalesTestDb_{Guid.NewGuid()}")
            .Options;
        
        _mockLogger = new Mock<ILogger<SaleRepository>>();
        
        // Seed the database
        using var context = new DefaultContext(_dbContextOptions);
        SeedDatabase(context);
    }
    
    private void SeedDatabase(DefaultContext context)
    {
        // Create some test sales
        var sale1 = new Sale(Guid.NewGuid(), "Cliente 1", Guid.NewGuid(), "Filial 1");
        sale1.AddItem(Guid.NewGuid(), "Produto 1", 5, 10.0m);
        sale1.AddItem(Guid.NewGuid(), "Produto 2", 3, 20.0m);
        
        var sale2 = new Sale(Guid.NewGuid(), "Cliente 2", Guid.NewGuid(), "Filial 2");
        sale2.AddItem(Guid.NewGuid(), "Produto 3", 10, 15.0m);
        
        context.Sales.AddRange(sale1, sale2);
        context.SaveChanges();
    }
    
    [Fact]
    public async Task CreateAsync_ShouldAddSaleToDatabase()
    {
        // Arrange
        using var context = new DefaultContext(_dbContextOptions);
        var repository = new SaleRepository(context);
        
        var customerId = Guid.NewGuid();
        var branchId = Guid.NewGuid();
        var sale = new Sale(customerId, "Novo Cliente", branchId, "Nova Filial");
        sale.AddItem(Guid.NewGuid(), "Novo Produto", 5, 10.0m);
        
        // Act
        var result = await repository.CreateAsync(sale);
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal(sale.Id, result.Id);
        
        // Verify it's in the database
        var savedSale = await context.Sales
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.Id == sale.Id);
        
        Assert.NotNull(savedSale);
        Assert.Equal("Novo Cliente", savedSale.CustomerName);
        Assert.Single(savedSale.Items);
    }
    
    [Fact]
    public async Task GetByIdAsync_ExistingSale_ShouldReturnSale()
    {
        // Arrange
        using var context = new DefaultContext(_dbContextOptions);
        var repository = new SaleRepository(context);
        
        var existingSaleId = context.Sales.First().Id;
        
        // Act
        var result = await repository.GetByIdAsync(existingSaleId);
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal(existingSaleId, result.Id);
        Assert.NotEmpty(result.Items);
    }
    
    [Fact]
    public async Task GetByIdAsync_NonExistingSale_ShouldReturnNull()
    {
        // Arrange
        using var context = new DefaultContext(_dbContextOptions);
        var repository = new SaleRepository(context);
        
        // Act
        var result = await repository.GetByIdAsync(Guid.NewGuid());
        
        // Assert
        Assert.Null(result);
    }
    
    [Fact]
    public async Task UpdateAsync_ShouldUpdateSaleInDatabase()
    {
        // Arrange
        using var context = new DefaultContext(_dbContextOptions);
        var repository = new SaleRepository(context);
        
        var existingSale = await context.Sales
            .Include(s => s.Items)
            .FirstAsync();
        
        var originalName = existingSale.CustomerName;
        var newName = "Cliente Atualizado";
        
        // Update the sale
        existingSale.UpdateCustomerInfo(existingSale.CustomerId, newName);
        
        // Act
        var result = await repository.UpdateAsync(existingSale);
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal(newName, result.CustomerName);
        Assert.NotEqual(originalName, result.CustomerName);
        
        // Verify it's updated in the database
        var updatedSale = await context.Sales.FindAsync(existingSale.Id);
        Assert.Equal(newName, updatedSale.CustomerName);
    }
    
    [Fact]
    public async Task GetAllAsync_ShouldReturnPaginatedResults()
    {
        // Arrange
        using var context = new DefaultContext(_dbContextOptions);
        var repository = new SaleRepository(context);
        
        // Act
        var (sales, totalCount) = await repository.GetAllAsync(1, 10);
        
        // Assert
        Assert.Equal(2, totalCount); // We seeded 2 sales
        Assert.Equal(2, sales.Count());
    }
    
    [Fact]
    public async Task GetByCustomerIdAsync_ShouldReturnFilteredResults()
    {
        // Arrange
        using var context = new DefaultContext(_dbContextOptions);
        var repository = new SaleRepository(context);
        
        var existingSale = await context.Sales.FirstAsync();
        var customerId = existingSale.CustomerId;
        
        // Act
        var (sales, totalCount) = await repository.GetByCustomerIdAsync(customerId, 1, 10);
        
        // Assert
        Assert.Equal(1, totalCount);
        Assert.Single(sales);
        Assert.Equal(customerId, sales.First().CustomerId);
    }
}
