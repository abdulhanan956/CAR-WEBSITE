using System;
using System.Collections.Generic;

namespace CAR_WEBSITE.Models;

public partial class Car
{
    public int CarId { get; set; }

    public int DealerId { get; set; }

    public int BrandId { get; set; }

    public int CategoryId { get; set; }

    public string Title { get; set; } = null!;

    public string Model { get; set; } = null!;

    public int Year { get; set; }

    public decimal Price { get; set; }

    public int Mileage { get; set; }

    public string FuelType { get; set; } = null!;

    public string Transmission { get; set; } = null!;

    public string? Color { get; set; }

    public string Condition { get; set; } = null!;

    public int StockQuantity { get; set; }

    public string Status { get; set; } = null!;

    public string? Description { get; set; }

    public string? MainImageUrl { get; set; }

    public string? MainImagePublicId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Brand Brand { get; set; } = null!;

    public virtual ICollection<CarImage> CarImages { get; set; } = new List<CarImage>();

    public virtual CarSpecification? CarSpecification { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<CompareItem> CompareItems { get; set; } = new List<CompareItem>();

    public virtual DealerProfile Dealer { get; set; } = null!;

    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    public virtual ICollection<Inquiry> Inquiries { get; set; } = new List<Inquiry>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<TestDriveBooking> TestDriveBookings { get; set; } = new List<TestDriveBooking>();
}
