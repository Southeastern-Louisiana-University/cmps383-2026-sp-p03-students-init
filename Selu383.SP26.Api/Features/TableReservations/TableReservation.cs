using Selu383.SP26.Api.Features.Auth;
using Selu383.SP26.Api.Features.Locations;

namespace Selu383.SP26.Api.Features.TableReservations;

public enum ReservationStatus
{
    Pending,
    Confirmed,
    Cancelled,
    Completed
}

public class TableReservation
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public virtual User Customer { get; set; } = null!;
    public int LocationId { get; set; }
    public virtual Location Location { get; set; } = null!;
    public DateTimeOffset ReservationTime { get; set; }
    public int GuestCount { get; set; }
    public ReservationStatus Status { get; set; }
}
