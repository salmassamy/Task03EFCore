using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task03EFCore.Models
{
    public class Phone
    {
        public string? PhoneNumber { get; set; }

        public int AirlineId { get; set; }

        public Airline? Airline { get; set; }
    }
}
