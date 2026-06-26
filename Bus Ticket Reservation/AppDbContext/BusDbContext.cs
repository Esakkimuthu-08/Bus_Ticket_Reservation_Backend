using Bus_Ticket_Reservation.Models;
using Microsoft.EntityFrameworkCore;

namespace Bus_Ticket_Reservation.AppDbContext
{
    public class BusDbContext(DbContextOptions dbContextOptions) : DbContext(dbContextOptions)
    {
        public DbSet<Bus> Buses { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        public DbSet<Ticket> Tickets { get; set; }

    }

}
