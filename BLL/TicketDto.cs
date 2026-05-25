namespace TheaterBoxOffice.BLL
{
    public class TicketDto
    {
        public int Id { get; set; }
        public string PlayTitle { get; set; }
        public decimal PricePaid { get; set; }
        public bool IsReturned { get; set; }
    }
}