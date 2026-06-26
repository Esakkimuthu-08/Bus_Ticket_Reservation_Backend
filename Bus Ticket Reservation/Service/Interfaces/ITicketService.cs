using Bus_Ticket_Reservation.Models;
using Bus_Ticket_Reservation.Request;

namespace Bus_Ticket_Reservation.Service.Interfaces
{
    public interface ITicketService
    {
        Task GenerateTicket(TicketDto ticketdto);
        Task<Ticket> GetTicketById(int id);
    }
}
