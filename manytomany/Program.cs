using manytomany.Data;
using manytomany.Entities;
using System.Linq;

namespace manytomany
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AppDbContext db = new AppDbContext();


            while (true)
            {
                Console.WriteLine("---- TRAIN TICKET SYSTEM ----");
                Console.WriteLine();

                var travels = db.Travels.ToList();

                foreach (var t in travels)
                {
                    Console.WriteLine(t.Id + " - " + t.FromCity + " -> " + t.ToCity + " " + t.Time);
                }

                Console.WriteLine();
                Console.WriteLine("Traveli sec");

                string input = Console.ReadLine();

                if (input == "0")
                    break;

                int id = int.Parse(input);

                var travel = db.Travels.FirstOrDefault(x => x.Id == id);

                if (travel != null)
                {
                    Console.WriteLine();
                    Console.WriteLine("Travel infos");
                    Console.WriteLine("From: " + travel.FromCity);
                    Console.WriteLine("To: " + travel.ToCity);
                    Console.WriteLine("Time: " + travel.Time);
                    Console.WriteLine("Train: " + travel.Train);
                    Console.WriteLine("Driver: " + travel.Driver);

                    Console.WriteLine();
                    Console.WriteLine("1 - Show tickets");
                    Console.WriteLine("0 - Back");

                    string ch = Console.ReadLine();

                    if (ch == "1")
                    {
                        var tickets = db.Tickets.Where(x => x.TravelId == travel.Id).ToList();

                        foreach (var t in tickets)
                        {
                            Console.WriteLine("Ticket price: " + t.Price);
                        }
                    }
                }

                Console.WriteLine();
            }
        }
    }
}