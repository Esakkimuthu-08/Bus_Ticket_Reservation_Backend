namespace Bus_Ticket_Reservation.Models
{
    
    public class Booking
    {
        public int BookingId { get; set; }

        public int BusId { get; set; }

        public string PassengerName { get; set; }
        public int Age { get; set; }

        public int SeatNumber { get; set; }

        public DateTime BookingDate { get; set; } = DateTime.Now;

        
        public Bus Bus { get; set; }
    }
}
