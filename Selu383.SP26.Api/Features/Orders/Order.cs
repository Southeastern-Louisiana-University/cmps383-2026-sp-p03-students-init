using Selu383.SP26.Api.Features.Auth;
using Selu383.SP26.Api.Features.Locations;

namespace Selu383.SP26.Api.Features.Orders;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public virtual User Customer { get; set; } = null!;
    public int LocationId { get; set; }
    public virtual Location Location { get; set; } = null!;
    public DateTimeOffset OrderDate { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
