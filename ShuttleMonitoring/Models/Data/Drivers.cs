using System.ComponentModel.DataAnnotations;

namespace ShuttleMonitoring.Models.Data
{
    public class Drivers
    {
        [Key]
        public int DriverID { get; set; }
        [Required]
        public string Name { get; set; }

        public string LisenseNo { get; set; }
        public int Contact { get; set; }
    }
}
