using System;
using System.Collections.Generic;

namespace ShuttleMonitoring.Models.Data.ShuttleProjectContext;

public partial class Shuttle
{
    public string ShuttleId { get; set; }

    public string PlateNumber { get; set; }

    public int Capacity { get; set; }

    public string Status { get; set; }

    public int DriverId { get; set; }

    public virtual Driver Driver { get; set; }

    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
