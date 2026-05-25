using Microsoft.EntityFrameworkCore;

namespace TheaterBoxOffice.DAL
{
    public class TheaterContext : DbContext
    {
        public DbSet<PlayEntity> Plays { get; set; }
        public DbSet<TicketEntity> Tickets { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=theater.db");
        }
    }
}