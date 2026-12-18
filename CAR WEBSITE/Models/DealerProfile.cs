using System;
using System.Collections.Generic;

namespace CAR_WEBSITE.Models;

public partial class DealerProfile
{
    public int DealerId { get; set; }

    public string UserId { get; set; } = null!;

    public string ShowroomName { get; set; } = null!;

    public string? LicenseNumber { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? Phone { get; set; }

    public string? LogoUrl { get; set; }

    public string? PublicId { get; set; }

    public bool IsVerified { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Car> Cars { get; set; } = new List<Car>();

    public virtual ICollection<Inquiry> Inquiries { get; set; } = new List<Inquiry>();

    public virtual ICollection<TestDriveBooking> TestDriveBookings { get; set; } = new List<TestDriveBooking>();

    public virtual AspNetUser User { get; set; } = null!;
}
