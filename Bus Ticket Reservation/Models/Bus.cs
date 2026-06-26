using System;

namespace Bus_Ticket_Reservation.Models
{
    public class Bus
    {
        public int Id { get; set; }
        public int BusNo { get; set; }
        public string Name { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }


    }
}
