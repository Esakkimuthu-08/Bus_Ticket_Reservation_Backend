using Bus_Ticket_Reservation.AppDbContext;
using Bus_Ticket_Reservation.Models;
using Bus_Ticket_Reservation.Repository.Interfaces;

namespace Bus_Ticket_Reservation.Repository
{
    public class BookingRepository(BusDbContext busDbContext ) : IBookingRepository
    {
        public async Task BookingSeat(Booking booking)
        {
            await busDbContext.Bookings.AddAsync( booking );    
            await busDbContext.SaveChangesAsync();
        }
    }
}
