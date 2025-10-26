// Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;
using Backend.Models.Entities;

namespace Backend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<HalloweenTicket> HalloweenTickets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<HalloweenTicket>()
                .HasIndex(t => t.TicketNumber)
                .IsUnique();

            modelBuilder.Entity<HalloweenTicket>()
                .Property(t => t.GuestNamesJson)
                .HasDefaultValue("[]");
        }
    }
}