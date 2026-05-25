using Microsoft.AspNetCore.Mvc;
using TheaterBoxOffice.BLL;
using System;

namespace TheaterBoxOffice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlaysController : ControllerBase
    {
        private readonly ITheaterService _service;

        public PlaysController(ITheaterService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetUpcomingPlays()
        {
            return Ok(_service.GetUpcomingPlays());
        }

        [HttpPost]
        public IActionResult AddPlay([FromBody] AddPlayDto dto)
        {
            try
            {
                _service.AddPlay(dto.Title, dto.Author, dto.Genre, dto.Date, dto.Seats, dto.Price);
                return Ok(new { Message = "Виставу успішно додано!" });
            }
            catch (Exception ex) { return BadRequest(new { Error = ex.Message }); }
        }

        [HttpDelete("{id}")]
        public IActionResult DeletePlay(int id)
        {
            try
            {
                _service.DeletePlay(id);
                return Ok(new { Message = $"Виставу з ID {id} видалено." });
            }
            catch (Exception ex) { return BadRequest(new { Error = ex.Message }); }
        }
    }
}