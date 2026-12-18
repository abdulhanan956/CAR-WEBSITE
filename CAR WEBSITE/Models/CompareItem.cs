using System;
using System.Collections.Generic;

namespace CAR_WEBSITE.Models;

public partial class CompareItem
{
    public int CompareItemId { get; set; }

    public int CompareListId { get; set; }

    public int CarId { get; set; }

    public DateTime AddedAt { get; set; }

    public virtual Car Car { get; set; } = null!;

    public virtual CompareList CompareList { get; set; } = null!;
}
