using System;
using System.Collections.Generic;

namespace ShuttleMonitoring.Models.Data.ShuttleProjectContext;

public partial class Driver
{
    public int DriverId { get; set; }

    public string Name { get; set; }

    public string LicenseNo { get; set; }

    public int? Contact { get; set; }

    public virtual ICollection<Shuttle> Shuttles { get; set; } = new List<Shuttle>();
}
