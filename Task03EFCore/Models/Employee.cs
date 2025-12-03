using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task03EFCore.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? Position { get; set; }
        public string? Gender { get; set; }
        public DateTime Birthday { get; set; }

        public int AirlineId { get; set; }

        public Airline? Airline { get; set; }

        public ICollection<Qualification> Qualifications { get; set; } = new HashSet<Qualification>();
        public int Salary { get;  set; }
    }
}
