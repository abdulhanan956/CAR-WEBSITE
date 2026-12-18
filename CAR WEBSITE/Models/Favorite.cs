using System;
using System.Collections.Generic;

namespace CAR_WEBSITE.Models;

public partial class Favorite
{
    public int FavoriteId { get; set; }

    public int CustomerId { get; set; }

    public int CarId { get; set; }

    public DateTime AddedAt { get; set; }

    public virtual Car Car { get; set; } = null!;

    public virtual CustomerProfile Customer { get; set; } = null!;
}
