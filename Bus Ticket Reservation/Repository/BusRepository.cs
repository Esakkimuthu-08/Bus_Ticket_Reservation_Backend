using Bus_Ticket_Reservation.AppDbContext;
using Bus_Ticket_Reservation.Models;
using Bus_Ticket_Reservation.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bus_Ticket_Reservation.Repository
{
    public class BusRepository(BusDbContext busDbContext) : IBusRepository
    {
        public async Task CreateBus(Bus bus)
        {
            await busDbContext.Buses.AddAsync(bus);
            await busDbContext.SaveChangesAsync();
        }

        public async Task<List<Bus>> GetAllBuses()
        {
            return await busDbContext.Buses.ToListAsync();
        }

        public async Task<Bus> GetBusById(int id)
        {
            return await busDbContext.Buses.FirstOrDefaultAsync(busId => busId.Id == id);
        }

        public async Task UpdateBus(Bus bus)
        {
            busDbContext.Buses.Update(bus);
            await busDbContext.SaveChangesAsync();
        }
    }
}
