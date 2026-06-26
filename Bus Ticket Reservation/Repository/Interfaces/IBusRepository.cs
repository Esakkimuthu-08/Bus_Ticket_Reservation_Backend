using Bus_Ticket_Reservation.Models;
using Bus_Ticket_Reservation.Request;

namespace Bus_Ticket_Reservation.Repository.Interfaces
{
    public interface IBusRepository
    {
        Task CreateBus(Bus bus);
        Task<Bus> GetBusById(int id);
        Task UpdateBus(Bus bus);
        Task<List<Bus>> GetAllBuses();
    }
}
