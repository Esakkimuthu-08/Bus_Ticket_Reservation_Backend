using Bus_Ticket_Reservation.Constant;
using Bus_Ticket_Reservation.Models;
using Bus_Ticket_Reservation.Request;
using Bus_Ticket_Reservation.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bus_Ticket_Reservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BusController(IBusService busService) : ControllerBase
    {
        [HttpPost("CreateBus")]

        public async Task<IActionResult> CreateBus([FromBody] BusDto busDto)
        {
            try
            {
                await busService.CreateBus(busDto);
                return Ok(ErrorConstant.Created);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            };
        }

        [HttpGet("GetAllBus")]

        public async Task<List<Bus>> GetAllBuses()
        {
            return await busService.GetAllBuses();
        }
    }
}
