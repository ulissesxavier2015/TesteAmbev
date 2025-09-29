using Ambev.DeveloperEvaluation.Domain.Common;
using Ambev.DeveloperEvaluation.Domain.Validation;
using System.Collections.ObjectModel;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents a sales record in the system.
/// This entity follows domain-driven design principles and includes business rules validation.
/// </summary>
public class Sale : BaseEntity
{
    private readonly List<SaleItem> _items = new();

    /// <summary>
    /// Gets the unique sale number.
    /// </summary>
    public string SaleNumber { get; private set; }

    /// <summary>
    /// Gets the date when the sale was made.
    /// </summary>
    public DateTime SaleDate { get; private set; }

    /// <summary>
    /// Gets the customer identifier.
    /// </summary>
    public Guid CustomerId { get; private set; }

    /// <summary>
    /// Gets the customer name.
    /// </summary>
    public string CustomerName { get; private set; }

    /// <summary>
    /// Gets the branch identifier where the sale was made.
    /// </summary>
    public Guid BranchId { get; private set; }

    /// <summary>
    /// Gets the branch name where the sale was made.
    /// </summary>
    public string BranchName { get; private set; }

    /// <summary>
    /// Gets the total amount of the sale.
    /// </summary>
    public decimal TotalAmount { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the sale is cancelled.
    /// </summary>
    public bool IsCancelled { get; private set; }

    /// <summary>
    /// Gets the date when the sale was created.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Gets the date when the sale was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>
    /// Gets the collection of items in this sale.
    /// </summary>
    public IReadOnlyCollection<SaleItem> Items => new ReadOnlyCollection<SaleItem>(_items);

    /// <summary>
    /// Initializes a new instance of the Sale class.
    /// </summary>
    public Sale()
    {
        SaleNumber = GenerateSaleNumber();
        SaleDate = DateTime.UtcNow;
        CreatedAt = DateTime.UtcNow;
        IsCancelled = false;
    }

    /// <summary>
    /// Initializes a new instance of the Sale class with customer and branch information.
    /// </summary>
    public Sale(Guid customerId, string customerName, Guid branchId, string branchName) : this()
    {
        CustomerId = customerId;
        CustomerName = customerName;
        BranchId = branchId;
        BranchName = branchName;
    }

    /// <summary>
    /// Adds an item to the sale.
    /// </summary>
    /// <param name="productId">The product identifier.</param>
    /// <param name="productName">The product name.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="unitPrice">The unit price.</param>
    /// <returns>The added sale item.</returns>
    public SaleItem AddItem(Guid productId, string productName, int quantity, decimal unitPrice)
    {
        if (quantity > 20)
        {
            throw new InvalidOperationException("Cannot sell more than 20 identical items.");
        }

        var item = new SaleItem(this.Id, productId, productName, quantity, unitPrice);
        _items.Add(item);
        
        RecalculateTotalAmount();
        UpdatedAt = DateTime.UtcNow;
        
        return item;
    }

    /// <summary>
    /// Removes an item from the sale.
    /// </summary>
    /// <param name="itemId">The item identifier to remove.</param>
    public void RemoveItem(Guid itemId)
    {
        var item = _items.FirstOrDefault(i => i.Id == itemId);
        if (item == null)
        {
            throw new InvalidOperationException($"Item with ID {itemId} not found in this sale.");
        }

        _items.Remove(item);
        RecalculateTotalAmount();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Updates the quantity of an existing item.
    /// </summary>
    /// <param name="itemId">The item identifier.</param>
    /// <param name="newQuantity">The new quantity.</param>
    public void UpdateItemQuantity(Guid itemId, int newQuantity)
    {
        if (newQuantity > 20)
        {
            throw new InvalidOperationException("Cannot sell more than 20 identical items.");
        }

        var item = _items.FirstOrDefault(i => i.Id == itemId);
        if (item == null)
        {
            throw new InvalidOperationException($"Item with ID {itemId} not found in this sale.");
        }

        item.UpdateQuantity(newQuantity);
        RecalculateTotalAmount();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Cancels the sale.
    /// </summary>
    public void Cancel()
    {
        if (IsCancelled)
        {
            throw new InvalidOperationException("Sale is already cancelled.");
        }

        IsCancelled = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Cancels a specific item in the sale.
    /// </summary>
    /// <param name="itemId">The item identifier to cancel.</param>
    public void CancelItem(Guid itemId)
    {
        var item = _items.FirstOrDefault(i => i.Id == itemId);
        if (item == null)
        {
            throw new InvalidOperationException($"Item with ID {itemId} not found in this sale.");
        }

        if (item.IsCancelled)
        {
            throw new InvalidOperationException("Item is already cancelled.");
        }

        item.Cancel();
        RecalculateTotalAmount();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Recalculates the total amount of the sale based on all items.
    /// </summary>
    private void RecalculateTotalAmount()
    {
        TotalAmount = _items
            .Where(i => !i.IsCancelled)
            .Sum(i => i.TotalAmount);
    }

    /// <summary>
    /// Generates a unique sale number.
    /// </summary>
    /// <returns>A unique sale number.</returns>
    private string GenerateSaleNumber()
    {
        return $"SALE-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
    }
}
