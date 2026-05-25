using System;

namespace TheaterBoxOffice.BLL
{
    public class PlayDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public DateTime Date { get; set; }
        public int AvailableSeats { get; set; }
        public decimal Price { get; set; }
    }
}