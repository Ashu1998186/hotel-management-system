using Microsoft.EntityFrameworkCore;
using HotelAPI.Models;

namespace HotelAPI.Data;

public class HotelDbContext : DbContext
{
    public HotelDbContext(DbContextOptions<HotelDbContext> options) : base(options) { }

    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Guest> Guests => Set<Guest>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Room>()
            .Property(r => r.PricePerNight)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<Reservation>()
            .Property(r => r.TotalAmount)
            .HasColumnType("decimal(10,2)");
    }
}