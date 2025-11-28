using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Task03EFCore.Models
{
    public class Airline
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? ContactPerson { get; set; }

        public ICollection<Phone>? Phones { get; set; }
     
        public ICollection<Employee>? Employees { get; set; }
     
        public ICollection<AirCraft>? AirCrafts { get; set; }
    
        public ICollection<Transaction>? Transactions { get; set; }
    }
}
