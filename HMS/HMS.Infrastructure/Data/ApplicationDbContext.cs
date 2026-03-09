using HMS.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HMS.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Hotel> Hotels { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Manager> Managers { get; set; }
    public DbSet<Guest> Guests { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<ReservationRoom> ReservationRooms { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Hotel Configuration
        builder.Entity<Hotel>(h =>
        {
            h.HasKey(e => e.Id);
            h.Property(e => e.Name).IsRequired().HasMaxLength(150);
            h.ToTable(t => t.HasCheckConstraint("CK_Hotel_Rating", "Rating >= 1 AND Rating <= 5"));
        });

        // Room Configuration
        builder.Entity<Room>(r =>
        {
            r.HasKey(e => e.Id);

            r.Property(e => e.Price).HasPrecision(18, 2);

            // ვამატებთ შეზღუდვას, რომ ფასი მეტი იყოს 0-ზე
            r.ToTable(t => t.HasCheckConstraint("CK_Room_Price", "Price > 0"));

            // Hotel - Room კავშირი (1 -> M)
            r.HasOne(e => e.Hotel)
             .WithMany(h => h.Rooms)
             .HasForeignKey(e => e.HotelId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // Manager Configuration
        builder.Entity<Manager>(m =>
        {
            m.HasKey(e => e.Id);
            // უნიკალური ველები
            m.HasIndex(e => e.Email).IsUnique();
            m.HasIndex(e => e.PersonalNumber).IsUnique();

            // Hotel - Manager კავშირი (1 -> M)
            m.HasOne(e => e.Hotel)
             .WithMany(h => h.Managers)
             .HasForeignKey(e => e.HotelId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // Guest Configuration
        builder.Entity<Guest>(g =>
        {
            g.HasKey(e => e.Id);
            // უნიკალური ველები
            g.HasIndex(e => e.PersonalNumber).IsUnique();
            g.HasIndex(e => e.PhoneNumber).IsUnique();
        });

        // Reservation Configuration
        builder.Entity<Reservation>(r =>
        {
            r.HasKey(e => e.Id);

            // Guest - Reservation კავშირი (1 -> M)
            r.HasOne(e => e.Guest)
             .WithMany(g => g.Reservations)
             .HasForeignKey(e => e.GuestId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ReservationRoom (Join Table MxM) Configuration
        builder.Entity<ReservationRoom>(rr =>
        {
            rr.HasKey(e => new { e.ReservationId, e.RoomId });

            rr.HasOne(e => e.Reservation)
              .WithMany(r => r.ReservationRooms)
              .HasForeignKey(e => e.ReservationId)
              .OnDelete(DeleteBehavior.Cascade);

            rr.HasOne(e => e.Room)
              .WithMany(r => r.ReservationRooms)
              .HasForeignKey(e => e.RoomId)
              .OnDelete(DeleteBehavior.Restrict); // ოთახს ვერ წაშლი თუ ჯავშანში ფიგურირებს
        });
    }
}