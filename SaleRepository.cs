using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Ambev.DeveloperEvaluation.ORM.Repositories;

/// <summary>
/// Repository implementation for Sale entity
/// </summary>
public class SaleRepository : ISaleRepository
{
    private readonly DefaultContext _context;

    /// <summary>
    /// Initializes a new instance of the SaleRepository class
    /// </summary>
    /// <param name="context">The database context</param>
    public SaleRepository(DefaultContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<Sale> CreateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        await _context.Sales.AddAsync(sale, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return sale;
    }

    /// <inheritdoc/>
    public async Task<Sale?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Sale?> GetBySaleNumberAsync(string saleNumber, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.SaleNumber == saleNumber, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Sale> UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        _context.Entry(sale).State = EntityState.Modified;
        
        // Handle items
        foreach (var item in sale.Items)
        {
            _context.Entry(item).State = _context.Set<SaleItem>().Any(i => i.Id == item.Id)
                ? EntityState.Modified
                : EntityState.Added;
        }
        
        await _context.SaveChangesAsync(cancellationToken);
        return sale;
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var sale = await _context.Sales.FindAsync(new object[] { id }, cancellationToken);
        if (sale == null)
            return false;

        _context.Sales.Remove(sale);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <inheritdoc/>
    public async Task<(IEnumerable<Sale> Sales, int TotalCount)> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _context.Sales.AsQueryable();
        return await GetPaginatedResultAsync(query, page, pageSize, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<(IEnumerable<Sale> Sales, int TotalCount)> GetByCustomerIdAsync(Guid customerId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _context.Sales.Where(s => s.CustomerId == customerId);
        return await GetPaginatedResultAsync(query, page, pageSize, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<(IEnumerable<Sale> Sales, int TotalCount)> GetByBranchIdAsync(Guid branchId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _context.Sales.Where(s => s.BranchId == branchId);
        return await GetPaginatedResultAsync(query, page, pageSize, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<(IEnumerable<Sale> Sales, int TotalCount)> GetByDateRangeAsync(DateTime startDate, DateTime endDate, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _context.Sales.Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate);
        return await GetPaginatedResultAsync(query, page, pageSize, cancellationToken);
    }

    private async Task<(IEnumerable<Sale> Sales, int TotalCount)> GetPaginatedResultAsync(
        IQueryable<Sale> query, int page, int pageSize, CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        
        var sales = await query
            .OrderByDescending(s => s.SaleDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(s => s.Items)
            .ToListAsync(cancellationToken);

        return (sales, totalCount);
    }
}
