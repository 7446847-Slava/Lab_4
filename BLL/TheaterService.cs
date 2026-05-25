using System;
using System.Collections.Generic;
using System.Linq;
using TheaterBoxOffice.Core;
using TheaterBoxOffice.DAL;

namespace TheaterBoxOffice.BLL
{
    public class TheaterService : ITheaterService
    {
        private readonly IUnitOfWork _uow;

        public TheaterService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public List<PlayDto> GetUpcomingPlays()
        {
            var repo = _uow.Repository<PlayEntity>();
            return repo.Find(p => p.Date > DateTime.Now)
                       .Select(p => new PlayDto 
                       { 
                           Id = p.Id, Title = p.Title, Author = p.Author, 
                           Date = p.Date, AvailableSeats = p.AvailableSeats, Price = p.BasePrice 
                       }).ToList();
        }

        public TicketDto BuyTicket(int playId)
        {
            var play = _uow.Repository<PlayEntity>().GetById(playId);
            if (play == null) throw new Exception("Виставу не знайдено.");
            if (play.AvailableSeats <= 0) throw new Exception("Немає вільних місць.");

            play.AvailableSeats--;
            var ticket = new TicketEntity { PlayId = play.Id, PurchaseDate = DateTime.Now, PricePaid = play.BasePrice, IsReturned = false };

            _uow.Repository<TicketEntity>().Add(ticket);
            _uow.Save();

            return new TicketDto { Id = ticket.Id, PlayTitle = play.Title, PricePaid = ticket.PricePaid, IsReturned = ticket.IsReturned };
        }

        public decimal ReturnTicket(int ticketId)
        {
            var ticket = _uow.Repository<TicketEntity>().GetById(ticketId);
            if (ticket == null || ticket.IsReturned) throw new Exception("Квиток не знайдено або вже повернуто.");

            var play = _uow.Repository<PlayEntity>().GetById(ticket.PlayId);
            if ((play.Date - DateTime.Now).TotalDays < 2) throw new Exception("Неможливо повернути квиток менше ніж за 2 дні до вистави.");

            ticket.IsReturned = true;
            play.AvailableSeats++; 
            _uow.Save();
            
            return ticket.PricePaid * 0.8m;
        }
        
        public void AddPlay(string title, string author, string genre, DateTime date, int seats, decimal price)
        {
            var newPlay = new PlayEntity { Title = title, Author = author, Genre = genre, Date = date, TotalSeats = seats, AvailableSeats = seats, BasePrice = price };
            _uow.Repository<PlayEntity>().Add(newPlay);
            _uow.Save();
        }

        public void DeletePlay(int playId)
        {
            var repo = _uow.Repository<PlayEntity>();
            var play = repo.GetById(playId);
            if (play == null) throw new Exception("Виставу не знайдено.");
            
            repo.Remove(play);
            _uow.Save();
        }
        
        public void SeedData()
        {
            var repo = _uow.Repository<PlayEntity>();
            if (!repo.GetAll().Any())
            {
                repo.Add(new PlayEntity { Author = "Лесь Подерв'янський", Title = "Гамлет", Genre = "Трагедія", Date = DateTime.Now.AddDays(10), TotalSeats = 50, AvailableSeats = 50, BasePrice = 300 });
                _uow.Save();
            }
        }

        public List<TicketDto> GetAllTickets()
        {
            var tickets = _uow.Repository<TicketEntity>().GetAll();
            var plays = _uow.Repository<PlayEntity>().GetAll().ToDictionary(p => p.Id, p => p.Title);

            return tickets.Select(t => new TicketDto
        {
            Id = t.Id,
            PlayTitle = plays.ContainsKey(t.PlayId) ? plays[t.PlayId] : "Невідомо",
            PricePaid = t.PricePaid,
            IsReturned = t.IsReturned
        }).ToList();
}
    }
}