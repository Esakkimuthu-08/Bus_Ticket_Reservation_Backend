using Bus_Ticket_Reservation.Constant;
using Bus_Ticket_Reservation.Models;
using Bus_Ticket_Reservation.Repository.Interfaces;
using Bus_Ticket_Reservation.Request;
using Bus_Ticket_Reservation.Service.Interfaces;

namespace Bus_Ticket_Reservation.Service
{
    public class TicketService(ITicketRepository ticketRepository) : ITicketService
    {
        public async Task GenerateTicket(TicketDto ticketdto)
        {

            Ticket ticket = new Ticket()
            {
                BookingId = ticketdto.BookingId,
                TicketId = Guid.NewGuid().ToString().Substring(0, 8),
                GeneratedAt = DateTime.Now,
                Status = "Confirmed"
            };
            await ticketRepository.GenerateTicket(ticket);
        }

        public async Task<Ticket> GetTicketById(int id)
        {

            return await ticketRepository.GetTicketById(id) ?? throw new  KeyNotFoundException(ErrorConstant.NotFound); ;
        }
    }
}
