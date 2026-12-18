using System;
using System.Collections.Generic;

namespace CAR_WEBSITE.Models;

public partial class TestDriveBooking
{
    public int BookingId { get; set; }

    public int CustomerId { get; set; }

    public int CarId { get; set; }

    public int DealerId { get; set; }

    public DateOnly PreferredDate { get; set; }

    public string PreferredTime { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Car Car { get; set; } = null!;

    public virtual CustomerProfile Customer { get; set; } = null!;

    public virtual DealerProfile Dealer { get; set; } = null!;
}
