using System.ComponentModel.DataAnnotations;

namespace ShuttleMonitoring.Models.Data
{
    public class Passengers
    {
        [Key]
        public int PassengerId { get; set; }
        [Required]
        public string Name { get; set; }
        public string Email { get; set; }
        public string Type { get; set; }
    }
}
