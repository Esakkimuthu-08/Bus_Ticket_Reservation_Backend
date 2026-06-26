using Bus_Ticket_Reservation.Constant;
using Bus_Ticket_Reservation.Request;
using Bus_Ticket_Reservation.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bus_Ticket_Reservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController(IBookingService bookingService) : ControllerBase
    {
        [HttpPost("BookSeats")]
        public async Task<IActionResult> BookingSeat([FromBody] BookingDto bookingDto)
        {
            try
            {
                await bookingService.BookingSeat(bookingDto);
                return Ok(ErrorConstant.Created);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
