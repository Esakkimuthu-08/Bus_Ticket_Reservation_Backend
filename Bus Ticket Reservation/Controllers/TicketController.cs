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
    public class TicketController(ITicketService ticketService) : ControllerBase
    {
        [HttpPost("generateTicket")]
        public async Task<IActionResult> GenerateTicket([FromBody] TicketDto ticketDto)
        {
            try
            {
                await ticketService.GenerateTicket(ticketDto);
                return Ok(ErrorConstant.Created);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetTicketById")]

        public async Task<Ticket> GetTicketById(int id)
        {

            return await ticketService.GetTicketById(id);


        }
    }
}
