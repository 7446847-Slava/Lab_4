using System;

namespace TheaterBoxOffice.DAL
{
    public class TicketEntity
    {
        public int Id { get; set; }
        public int PlayId { get; set; }
        public PlayEntity Play { get; set; }
        public DateTime PurchaseDate { get; set; }
        public bool IsReturned { get; set; }
        public decimal PricePaid { get; set; }
    }
}