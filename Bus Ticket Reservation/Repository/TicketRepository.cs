using Bus_Ticket_Reservation.AppDbContext;
using Bus_Ticket_Reservation.Models;
using Bus_Ticket_Reservation.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bus_Ticket_Reservation.Repository
{
    public class TicketRepository(BusDbContext busDbContext) : ITicketRepository
    {
        public async Task GenerateTicket(Ticket ticket)
        {
            await busDbContext.Tickets.AddAsync(ticket);
            await busDbContext.SaveChangesAsync();
        }

        public async Task<Ticket> GetTicketById(int id)
        {
            return await busDbContext.Tickets
                .Include(book => book.Booking)
                .ThenInclude(bus => bus.Bus)
                .FirstOrDefaultAsync(ticket => ticket.Id == id);
        }
    }
}
