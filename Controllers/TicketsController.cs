using Microsoft.AspNetCore.Mvc;
using TheaterBoxOffice.BLL;
using System;

namespace TheaterBoxOffice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly ITheaterService _service;

        public TicketsController(ITheaterService service)
        {
            _service = service;
        }

        [HttpPost("buy/{playId}")]
        public IActionResult BuyTicket(int playId)
        {
            try
            {
                var ticket = _service.BuyTicket(playId);
                return Ok(ticket);
            }
            catch (Exception ex) { return BadRequest(new { Error = ex.Message }); }
        }

        [HttpPut("return/{ticketId}")]
        public IActionResult ReturnTicket(int ticketId)
        {
            try
            {
                decimal refund = _service.ReturnTicket(ticketId);
                return Ok(new { Message = "Квиток повернуто.", RefundAmount = refund });
            }
            catch (Exception ex) { return BadRequest(new { Error = ex.Message }); }
        }

        [HttpGet]
        public IActionResult GetAllTickets()
        {
            return Ok(_service.GetAllTickets());
        }
    }
}