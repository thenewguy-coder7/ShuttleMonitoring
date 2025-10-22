using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ShuttleMonitoring.Models.Data
{
    public class Routes
    { 
            [Key]
            public int RouteID { get; set; }
            [Required]
            public string RouteName { get; set; }

            public string StartPoint { get; set; }
            public int EndPoint { get; set; }
    }
}
