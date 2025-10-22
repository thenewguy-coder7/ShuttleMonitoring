using Microsoft.AspNetCore.Identity;

namespace ShuttleMonitoring.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
