namespace Vending.Domain.Entities;

public class PaymentMethod
{
    public short PaymentMethodId { get; set; }
    public string MethodName { get; set; } = string.Empty;

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}