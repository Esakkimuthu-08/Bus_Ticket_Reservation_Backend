using System.ComponentModel.DataAnnotations;

namespace Bus_Ticket_Reservation.Request
{
    public class BusDto
    {
        [Required]
        public int BusNo { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string From { get; set; }
        [Required]
        public string To { get; set; }
        [Required]
        public int TotalSeats { get; set; }
        [Required]
        public int AvailableSeats { get; set; }
    }
}
