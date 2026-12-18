using System;
using System.Collections.Generic;

namespace CAR_WEBSITE.Models;

public partial class Category
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<Car> Cars { get; set; } = new List<Car>();
}
