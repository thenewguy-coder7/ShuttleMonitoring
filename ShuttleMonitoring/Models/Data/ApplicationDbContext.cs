using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShuttleMonitoring.Controllers;
using ShuttleMonitoring.Models.Data;

namespace ShuttleMonitoring.Models.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    { 
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) 
        {
        }

        public DbSet<Routes> Routes { get; set; }
        public DbSet<Shuttles> Shuttles { get; set; }
        public DbSet<Passengers> Passengers { get; set; }
        public DbSet<Trips> Trips { get; set; }
        public DbSet<Drivers> Drivers { get; set; }


    }
}
