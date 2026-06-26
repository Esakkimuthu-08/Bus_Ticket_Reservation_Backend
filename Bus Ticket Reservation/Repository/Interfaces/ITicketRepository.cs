using Bus_Ticket_Reservation.Models;

namespace Bus_Ticket_Reservation.Repository.Interfaces
{
    public interface ITicketRepository
    {
        Task GenerateTicket(Ticket ticket);
        Task<Ticket> GetTicketById(int id);
    }
}
