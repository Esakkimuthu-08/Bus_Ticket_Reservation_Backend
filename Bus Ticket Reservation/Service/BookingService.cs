using Bus_Ticket_Reservation.Constant;
using Bus_Ticket_Reservation.Models;
using Bus_Ticket_Reservation.Repository.Interfaces;
using Bus_Ticket_Reservation.Request;
using Bus_Ticket_Reservation.Service.Interfaces;

namespace Bus_Ticket_Reservation.Service
{
    public class BookingService(IBookingRepository bookingRepository, IBusRepository busRepository) : IBookingService
    {
        public async Task BookingSeat(BookingDto bookingDto)
        {
            Bus bus = await busRepository.GetBusById(bookingDto.BusId) ?? throw new Exception(ErrorConstant.NotFound);

            if (bus.AvailableSeats <= 0)
            {
                throw new Exception(ErrorConstant.SeatNotAvailable);
            }

            Booking booking = new Booking()
            {
                BusId = bus.Id,
                PassengerName = bookingDto.PassengerName,
                Age = bookingDto.Age,
                SeatNumber = bookingDto.SeatNumber,
            };
            bus.AvailableSeats--;
            await busRepository.UpdateBus(bus);
            await bookingRepository.BookingSeat(booking);
        }
    }
}
