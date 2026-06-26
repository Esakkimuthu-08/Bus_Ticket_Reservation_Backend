using System.ComponentModel.DataAnnotations;

namespace Bus_Ticket_Reservation.Request
{
    public class BookingDto
    {
        [Required]
        public int BusId { get; set; }
        [Required]
        public string PassengerName { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]

        public int SeatNumber { get; set; }
    }
}
