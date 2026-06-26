using Bus_Ticket_Reservation.Request;

namespace Bus_Ticket_Reservation.Service.Interfaces
{
    public interface IBookingService
    {
        Task BookingSeat(BookingDto bookingDto);
    }
}
