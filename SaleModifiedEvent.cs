using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Events;

/// <summary>
/// Event raised when a sale is modified
/// </summary>
public class SaleModifiedEvent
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
    /// Gets the total amount of the sale.
    /// </summary>
    public decimal TotalAmount { get; }

    /// <summary>
    /// Gets the date when the sale was modified.
    /// </summary>
    public DateTime ModifiedAt { get; }

    /// <summary>
    /// Initializes a new instance of the SaleModifiedEvent class.
    /// </summary>
    public SaleModifiedEvent(Sale sale)
    {
        SaleId = sale.Id;
        SaleNumber = sale.SaleNumber;
        TotalAmount = sale.TotalAmount;
        ModifiedAt = DateTime.UtcNow;
    }
}
