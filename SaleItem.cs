using Ambev.DeveloperEvaluation.Domain.Common;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents an item in a sale.
/// This entity follows domain-driven design principles and includes business rules validation.
/// </summary>
public class SaleItem : BaseEntity
{
    /// <summary>
    /// Gets the sale identifier this item belongs to.
    /// </summary>
    public Guid SaleId { get; private set; }

    /// <summary>
    /// Gets the product identifier.
    /// </summary>
    public Guid ProductId { get; private set; }

    /// <summary>
    /// Gets the product name.
    /// </summary>
    public string ProductName { get; private set; }

    /// <summary>
    /// Gets the quantity of the product.
    /// </summary>
    public int Quantity { get; private set; }

    /// <summary>
    /// Gets the unit price of the product.
    /// </summary>
    public decimal UnitPrice { get; private set; }

    /// <summary>
    /// Gets the discount percentage applied to this item.
    /// </summary>
    public decimal DiscountPercentage { get; private set; }

    /// <summary>
    /// Gets the total discount amount applied to this item.
    /// </summary>
    public decimal DiscountAmount { get; private set; }

    /// <summary>
    /// Gets the total amount for this item after discount.
    /// </summary>
    public decimal TotalAmount { get; private set; }

    /// <summary>
    /// Gets a value indicating whether this item is cancelled.
    /// </summary>
    public bool IsCancelled { get; private set; }

    /// <summary>
    /// Initializes a new instance of the SaleItem class.
    /// </summary>
    protected SaleItem()
    {
    }

    /// <summary>
    /// Initializes a new instance of the SaleItem class with all required properties.
    /// </summary>
    public SaleItem(Guid saleId, Guid productId, string productName, int quantity, decimal unitPrice)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

        if (quantity > 20)
            throw new ArgumentException("Cannot sell more than 20 identical items.", nameof(quantity));

        if (unitPrice <= 0)
            throw new ArgumentException("Unit price must be greater than zero.", nameof(unitPrice));

        SaleId = saleId;
        ProductId = productId;
        ProductName = productName ?? throw new ArgumentNullException(nameof(productName));
        Quantity = quantity;
        UnitPrice = unitPrice;
        IsCancelled = false;

        CalculateDiscount();
        CalculateTotalAmount();
    }

    /// <summary>
    /// Updates the quantity of this item and recalculates discount and total amount.
    /// </summary>
    /// <param name="newQuantity">The new quantity.</param>
    public void UpdateQuantity(int newQuantity)
    {
        if (newQuantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.", nameof(newQuantity));

        if (newQuantity > 20)
            throw new ArgumentException("Cannot sell more than 20 identical items.", nameof(newQuantity));

        Quantity = newQuantity;
        CalculateDiscount();
        CalculateTotalAmount();
    }

    /// <summary>
    /// Cancels this item.
    /// </summary>
    public void Cancel()
    {
        IsCancelled = true;
    }

    /// <summary>
    /// Calculates the discount based on quantity according to business rules.
    /// </summary>
    private void CalculateDiscount()
    {
        // Business rules:
        // - Purchases above 4 identical items have a 10% discount
        // - Purchases between 10 and 20 identical items have a 20% discount
        // - Purchases below 4 items cannot have a discount

        if (Quantity >= 10 && Quantity <= 20)
        {
            DiscountPercentage = 0.20m; // 20% discount
        }
        else if (Quantity >= 4)
        {
            DiscountPercentage = 0.10m; // 10% discount
        }
        else
        {
            DiscountPercentage = 0m; // No discount
        }

        DiscountAmount = UnitPrice * Quantity * DiscountPercentage;
    }

    /// <summary>
    /// Calculates the total amount for this item after discount.
    /// </summary>
    private void CalculateTotalAmount()
    {
        decimal subtotal = UnitPrice * Quantity;
        TotalAmount = subtotal - DiscountAmount;
    }
}
