using System;
using System.Collections.Generic;

namespace CAR_WEBSITE.Models;

public partial class CustomerProfile
{
    public int CustomerId { get; set; }

    public string UserId { get; set; } = null!;

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? DrivingLicenseNo { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<CompareList> CompareLists { get; set; } = new List<CompareList>();

    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    public virtual ICollection<Inquiry> Inquiries { get; set; } = new List<Inquiry>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<TestDriveBooking> TestDriveBookings { get; set; } = new List<TestDriveBooking>();

    public virtual AspNetUser User { get; set; } = null!;
}
