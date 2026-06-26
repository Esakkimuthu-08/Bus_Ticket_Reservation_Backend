using Bus_Ticket_Reservation.Models;

namespace Bus_Ticket_Reservation.Repository.Interfaces
{
    public interface IBookingRepository
    {
        Task BookingSeat(Booking booking);
    }
}
