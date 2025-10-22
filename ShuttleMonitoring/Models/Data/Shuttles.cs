using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShuttleMonitoring.Models.Data
{
    public class Shuttles
    {
        [Key]
        public int ShuttleID { get; set; }
        public int PlateNumber { get; set; }

        public int Capacity { get; set; }

        public string Status { get; set; }
        [ForeignKey("Drivers")]
        public int DriverID { get; set; }
    }
}
