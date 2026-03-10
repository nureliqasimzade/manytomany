using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace manytomany.Entities
{
    public class WaitPoint
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public List<Travel> Travels { get; set; }
    }
}
