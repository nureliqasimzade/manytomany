using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace manytomany.Entities
{
    public class Travel
    {
        public int Id { get; set; }

        public int FromCityId { get; set; }

        public int ToCityId { get; set; }

        public int TrainId { get; set; }

        public int DriverId { get; set; }

        public string Time { get; set; }

        public City FromCity { get; set; }

        public City ToCity { get; set; }

        public Train Train { get; set; }

        public Driver Driver { get; set; }

        public List<Ticket> Tickets { get; set; }

        public List<WaitPoint> WaitPoints { get; set; }
    }
}