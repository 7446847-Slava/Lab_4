using System;
using System.Collections.Generic;

namespace TheaterBoxOffice.BLL
{
    public interface ITheaterService
    {
        List<PlayDto> GetUpcomingPlays();
        List<TicketDto> GetAllTickets();
        TicketDto BuyTicket(int playId);
        decimal ReturnTicket(int ticketId);
        void AddPlay(string title, string author, string genre, DateTime date, int seats, decimal price);
        void DeletePlay(int playId);
        void SeedData();
    }
}