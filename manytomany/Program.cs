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
                Console.WriteLine();
                Console.WriteLine("---- TRAIN SYSTEM ----");
                Console.WriteLine("1 - Add city");
                Console.WriteLine("2 - Show cities");
                Console.WriteLine("0 - Exit");

                Console.Write("Choice: ");

                string input = Console.ReadLine();

                if (input == "1")
                {
                    Console.Write("City name: ");

                    string name = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Name cannot be empty");
                        continue;
                    }

                    City city = new City();
                    city.Name = name;

                    db.Cities.Add(city);
                    db.SaveChanges();

                    Console.WriteLine("City added");
                }

                else if (input == "2")
                {
                    var cities = db.Cities.ToList();

                    if (cities.Count == 0)
                    {
                        Console.WriteLine("No cities yet");
                    }
                    else
                    {
                        foreach (var c in cities)
                        {
                            Console.WriteLine(c.Id + " " + c.Name);
                        }
                    }
                }

                else if (input == "0")
                {
                    break;
                }

                else
                {
                    Console.WriteLine("Wrong choice");
                }
            }
        }
    }
}