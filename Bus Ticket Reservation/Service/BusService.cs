using Bus_Ticket_Reservation.Models;
using Bus_Ticket_Reservation.Repository.Interfaces;
using Bus_Ticket_Reservation.Request;
using Bus_Ticket_Reservation.Service.Interfaces;

namespace Bus_Ticket_Reservation.Service
{
    public class BusService(IBusRepository busRepository) : IBusService
    {
        public async Task CreateBus(BusDto busDto)
        {
            Bus bus = new Bus()
            {
                BusNo = busDto.BusNo,
                Name = busDto.Name,
                From = busDto.From,
                To = busDto.To,
                DepartureTime = DateTime.Now,
                ArrivalTime = DateTime.Now,
                TotalSeats = busDto.TotalSeats,
                AvailableSeats = busDto.AvailableSeats,
            };
            await busRepository.CreateBus(bus);
        }

        public async Task<List<Bus>> GetAllBuses()
        {
           return await busRepository.GetAllBuses();
        }
    }
}
