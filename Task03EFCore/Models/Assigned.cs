using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task03EFCore.Models
{
    public class Assigned
    {
        public int? AirCraftId { get; set; }
        public int? RouteId { get; set; }

        public DateTime? Departure { get; set; }
        public DateTime? Arrival { get; set; }
        public int? NumOfPassengers { get; set; }
        public decimal? Price { get; set; }

        public AirCraft? AirCraft { get; set; }
        public Route? Route { get; set; }
    }
}
