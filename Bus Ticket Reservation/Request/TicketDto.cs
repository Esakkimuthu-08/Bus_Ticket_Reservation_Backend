using System.ComponentModel.DataAnnotations;

namespace Bus_Ticket_Reservation.Request
{
    public class TicketDto
    {
        [Required]
        public int BookingId { get; set; }

    }
}
