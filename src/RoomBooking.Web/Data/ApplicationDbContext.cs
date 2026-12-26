using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RoomBooking.Web.Domain.Entities;

namespace RoomBooking.Web.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(u => u.FullName)
                .HasMaxLength(100)
                .IsRequired();
        });

        builder.Entity<Room>(entity =>
        {
            entity.Property(r => r.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(r => r.Name)
                .IsUnique();

            entity.Property(r => r.IsActive)
                .HasDefaultValue(true);
        });

        builder.Entity<Booking>(entity =>
        {
            entity.Property(b => b.Title)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(b => b.Description)
                .HasMaxLength(500);

            entity.HasIndex(b => new { b.RoomId, b.StartTime });

            entity.HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
