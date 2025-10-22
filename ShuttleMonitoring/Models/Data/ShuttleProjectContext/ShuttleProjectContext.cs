using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ShuttleMonitoring.Models.Data.ShuttleProjectContext;

public partial class ShuttleProjectContext : DbContext
{
    public ShuttleProjectContext()
    {
    }

    public ShuttleProjectContext(DbContextOptions<ShuttleProjectContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Driver> Drivers { get; set; }

    public virtual DbSet<Passenger> Passengers { get; set; }

    public virtual DbSet<Route> Routes { get; set; }

    public virtual DbSet<Shuttle> Shuttles { get; set; }

    public virtual DbSet<Trip> Trips { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-SOHL0DV\\SQLEXPRESS;Database=ShuttleProject; Integrated Security = true; TrustServerCertificate=True; MultipleActiveResultSets=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Driver>(entity =>
        {
            entity.HasKey(e => e.DriverId)
                .HasName("PK2")
                .IsClustered(false);

            entity.Property(e => e.DriverId).HasColumnName("DriverID");
            entity.Property(e => e.LicenseNo)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Passenger>(entity =>
        {
            entity.HasKey(e => e.PassengerId)
                .HasName("PK5")
                .IsClustered(false);

            entity.Property(e => e.PassengerId).HasColumnName("PassengerID");
            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Type)
                .IsRequired()
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Route>(entity =>
        {
            entity.HasKey(e => e.RouteId)
                .HasName("PK3")
                .IsClustered(false);

            entity.Property(e => e.RouteId)
                .ValueGeneratedNever()
                .HasColumnName("RouteID");
            entity.Property(e => e.EndPoint)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.RouteName)
                .IsRequired()
                .HasMaxLength(15);
            entity.Property(e => e.StartPoint)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Shuttle>(entity =>
        {
            entity.HasKey(e => e.ShuttleId)
                .HasName("PK1")
                .IsClustered(false);

            entity.Property(e => e.ShuttleId)
                .HasMaxLength(18)
                .HasColumnName("ShuttleID");
            entity.Property(e => e.DriverId).HasColumnName("DriverID");
            entity.Property(e => e.PlateNumber)
                .IsRequired()
                .HasMaxLength(10);
            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.Driver).WithMany(p => p.Shuttles)
                .HasForeignKey(d => d.DriverId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("RefDrivers5");
        });

        modelBuilder.Entity<Trip>(entity =>
        {
            entity.HasKey(e => e.TripId)
                .HasName("PK4")
                .IsClustered(false);

            entity.Property(e => e.TripId)
                .ValueGeneratedNever()
                .HasColumnName("TripID");
            entity.Property(e => e.PassengerId).HasColumnName("PassengerID");
            entity.Property(e => e.RouteId).HasColumnName("RouteID");
            entity.Property(e => e.ShuttleId)
                .IsRequired()
                .HasMaxLength(18)
                .HasColumnName("ShuttleID");
            entity.Property(e => e.TripStatus)
                .IsRequired()
                .HasMaxLength(15)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.Passenger).WithMany(p => p.Trips)
                .HasForeignKey(d => d.PassengerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("RefPassengers3");

            entity.HasOne(d => d.Route).WithMany(p => p.Trips)
                .HasForeignKey(d => d.RouteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("RefRoutes2");

            entity.HasOne(d => d.Shuttle).WithMany(p => p.Trips)
                .HasForeignKey(d => d.ShuttleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("RefShuttles1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
