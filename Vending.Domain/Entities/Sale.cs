namespace Vending.Domain.Entities;

public class Sale
{
    public Guid SaleId { get; set; }
    public Guid MachineId { get; set; }
    public Guid ProductId { get; set; }
    public short PaymentMethodId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime SaleDateTime { get; set; }

    public VendingMachine? Machine { get; set; }
    public Product? Product { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
}