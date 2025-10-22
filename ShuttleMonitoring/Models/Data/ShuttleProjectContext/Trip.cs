using System;
using System.Collections.Generic;

namespace ShuttleMonitoring.Models.Data.ShuttleProjectContext;

public partial class Trip
{
    public int TripId { get; set; }

    public string ShuttleId { get; set; }

    public int RouteId { get; set; }

    public TimeOnly? DepartutreTime { get; set; }

    public TimeOnly? ArrivalTime { get; set; }

    public string TripStatus { get; set; }

    public int PassengerId { get; set; }

    public virtual Passenger Passenger { get; set; }

    public virtual Route Route { get; set; }

    public virtual Shuttle Shuttle { get; set; }
}
