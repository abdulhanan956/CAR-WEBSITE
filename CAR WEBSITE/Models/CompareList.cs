using System;
using System.Collections.Generic;

namespace CAR_WEBSITE.Models;

public partial class CompareList
{
    public int CompareListId { get; set; }

    public int CustomerId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<CompareItem> CompareItems { get; set; } = new List<CompareItem>();

    public virtual CustomerProfile Customer { get; set; } = null!;
}
