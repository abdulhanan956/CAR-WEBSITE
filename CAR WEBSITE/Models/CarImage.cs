using System;
using System.Collections.Generic;

namespace CAR_WEBSITE.Models;

public partial class CarImage
{
    public int ImageId { get; set; }

    public int CarId { get; set; }

    public string ImageUrl { get; set; } = null!;

    public string? PublicId { get; set; }

    public bool IsPrimary { get; set; }

    public DateTime UploadedAt { get; set; }

    public virtual Car Car { get; set; } = null!;
}
