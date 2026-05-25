using System;

namespace TheaterBoxOffice.BLL
{
    public class AddPlayDto
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public DateTime Date { get; set; }
        public int Seats { get; set; }
        public decimal Price { get; set; }
    }
}