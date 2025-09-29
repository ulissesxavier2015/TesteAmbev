using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Events;

/// <summary>
/// Event raised when a sale item is cancelled
/// </summary>
public class ItemCancelledEvent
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
    /// Gets the item identifier.
    /// </summary>
    public Guid ItemId { get; }

    /// <summary>
    /// Gets the product identifier.
    /// </summary>
    public Guid ProductId { get; }

    /// <summary>
    /// Gets the product name.
    /// </summary>
    public string ProductName { get; }

    /// <summary>
    /// Gets the date when the item was cancelled.
    /// </summary>
    public DateTime CancelledAt { get; }

    /// <summary>
    /// Initializes a new instance of the ItemCancelledEvent class.
    /// </summary>
    public ItemCancelledEvent(Sale sale, SaleItem item)
    {
        SaleId = sale.Id;
        SaleNumber = sale.SaleNumber;
        ItemId = item.Id;
        ProductId = item.ProductId;
        ProductName = item.ProductName;
        CancelledAt = DateTime.UtcNow;
    }
}
