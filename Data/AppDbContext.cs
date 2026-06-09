using APBD_Test2.Entities;
using Microsoft.EntityFrameworkCore;

namespace APBD_Test2.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions options) : base(options) {}
    
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<Guest> Guests { get; set; }
    public DbSet<ReservationService> ReservationServices { get; set; }
    public DbSet<Service> Services { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<ReservationService>()
            .HasKey(rs => new {rs.ReservationId, rs.ServiceId});
    }
}