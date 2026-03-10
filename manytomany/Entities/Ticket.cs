using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace manytomany.Entities
{
    public class Ticket
    {
        public int Id { get; set; }

        public int TravelId { get; set; }

        public decimal Price { get; set; }

        public Travel Travel { get; set; }
    }
}