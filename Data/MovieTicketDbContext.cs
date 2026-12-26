using Microsoft.EntityFrameworkCore;
using MovieTicketWeb.Models;

namespace MovieTicketWeb.Data;

public class MovieTicketDbContext : DbContext
{

    //base (options) passing objects to EF core
    public MovieTicketDbContext(DbContextOptions<MovieTicketDbContext> options) : base(options)
    {
        
    }

    public DbSet<MovieDb> MovieDbs => Set<MovieDb>();

    public DbSet<MovieDbOption> MovieDbOptions => Set<MovieDbOption>();

    public DbSet<MovieDbTimeSlot> MovieDbTimeSlots => Set<MovieDbTimeSlot>();

    // HW5: the two order tables.
    public DbSet<OrderDb> OrderDbs => Set<OrderDb>();

    public DbSet<OrderDbItem> OrderDbItems => Set<OrderDbItem>();

    //WK 13
    public DbSet<UserDb> UserDbs => Set<UserDb>();

    // Explicitly link each child table's MovieId to MovieDbs.MovieId.
    // Because the entity type is named MovieDb, EF Core cannot safely infer
    // these foreign keys by name alone without configuration.
    // The explicit relationships connect each child MovieId foreign key to its MovieDb parent.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MovieDb>()
            .HasMany(movie => movie.Options)
            .WithOne()
            .HasForeignKey(option => option.MovieId);

        modelBuilder.Entity<MovieDb>()
            .HasMany(movie => movie.TimeSlots)
            .WithOne()
            .HasForeignKey(slot => slot.MovieId);

        modelBuilder.Entity<OrderDb>()
            .HasMany(order => order.Items)
            .WithOne()
            .HasForeignKey(item => item.OrderId); // HW5: order -> ticket lines
    }
}
