using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Events;

/// <summary>
/// Event raised when a new sale is created
/// </summary>
public class SaleCreatedEvent
{
    /// <summary>
    /// Gets the sale identifier.
    /// </summary>
    public Guid SaleId { get; }

    /// <summary>
    /// Gets the sale number.
    /// </summary>
    public string SaleNumber { get; }

    /// <summary>
    /// Gets the customer identifier.
    /// </summary>
    public Guid CustomerId { get; }

    /// <summary>
    /// Gets the branch identifier.
    /// </summary>
    public Guid BranchId { get; }

    /// <summary>
    /// Gets the total amount of the sale.
    /// </summary>
    public decimal TotalAmount { get; }

    /// <summary>
    /// Gets the date when the sale was created.
    /// </summary>
    public DateTime CreatedAt { get; }

    /// <summary>
    /// Initializes a new instance of the SaleCreatedEvent class.
    /// </summary>
    public SaleCreatedEvent(Sale sale)
    {
        SaleId = sale.Id;
        SaleNumber = sale.SaleNumber;
        CustomerId = sale.CustomerId;
        BranchId = sale.BranchId;
        TotalAmount = sale.TotalAmount;
        CreatedAt = DateTime.UtcNow;
    }
}
