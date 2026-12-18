using System;
using System.Collections.Generic;

namespace CAR_WEBSITE.Models;

public partial class CarSpecification
{
    public int SpecId { get; set; }

    public int CarId { get; set; }

    public string? EngineCapacity { get; set; }

    public string? Horsepower { get; set; }

    public string? Torque { get; set; }

    public int? SeatingCapacity { get; set; }

    public string? FuelTankCapacity { get; set; }

    public string? TopSpeed { get; set; }

    public string? FeaturesJson { get; set; }

    public virtual Car Car { get; set; } = null!;
}
