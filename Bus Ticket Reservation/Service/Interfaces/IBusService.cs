using Bus_Ticket_Reservation.Models;
using Bus_Ticket_Reservation.Request;

namespace Bus_Ticket_Reservation.Service.Interfaces
{
    public interface IBusService
    {
        Task CreateBus(BusDto busDto);
        Task<List<Bus>> GetAllBuses();

    }
}
