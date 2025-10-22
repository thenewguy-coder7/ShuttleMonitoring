using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShuttleMonitoring.Models.Data
{
    public class Trips
    {
        [Key]
        public int TripID { get; set; }
        [ForeignKey("Routes")]
        public int RouteId { get; set; }

        [ForeignKey("Shuttles")]
        public int ShuttleID { get; set; }
        public DateTime DepatureTime { get; set; } = DateTime.Now;
        public DateTime TripStatus { get; set; } = DateTime.Now;

        [ForeignKey("Passengers")]
        public int Passenger { get; set; }
    }
}
