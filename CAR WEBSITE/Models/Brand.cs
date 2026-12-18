using System;
using System.Collections.Generic;

namespace CAR_WEBSITE.Models;

public partial class Brand
{
    public int BrandId { get; set; }

    public string BrandName { get; set; } = null!;

    public string? LogoUrl { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<Car> Cars { get; set; } = new List<Car>();
}
