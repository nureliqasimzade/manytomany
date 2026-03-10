using Microsoft.EntityFrameworkCore;
using manytomany.Entities;

namespace manytomany.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<City> Cities { get; set; }

        public DbSet<Train> Trains { get; set; }

        public DbSet<Driver> Drivers { get; set; }

        public DbSet<Travel> Travels { get; set; }

        public DbSet<Ticket> Tickets { get; set; }

        public DbSet<WaitPoint> WaitPoints { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=TrainDb;Trusted_Connection=True;");
        }
    }
}