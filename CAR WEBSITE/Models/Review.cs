using System;
using System.Collections.Generic;

namespace CAR_WEBSITE.Models;

public partial class Review
{
    public int ReviewId { get; set; }

    public int CustomerId { get; set; }

    public int CarId { get; set; }

    public int Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Car Car { get; set; } = null!;

    public virtual CustomerProfile Customer { get; set; } = null!;
}
