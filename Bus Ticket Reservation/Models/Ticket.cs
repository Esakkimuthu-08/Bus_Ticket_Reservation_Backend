namespace Bus_Ticket_Reservation.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string TicketId { get; set; }

        public int BookingId { get; set; }
        public DateTime GeneratedAt { get; set; }

        public string Status { get; set; }

        public Booking Booking { get; set; }
    }
}
