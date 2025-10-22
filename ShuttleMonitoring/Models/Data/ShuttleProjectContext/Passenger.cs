using System;
using System.Collections.Generic;

namespace ShuttleMonitoring.Models.Data.ShuttleProjectContext;

public partial class Passenger
{
    public int PassengerId { get; set; }

    public string Name { get; set; }

    public string Email { get; set; }

    public string Type { get; set; }

    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
