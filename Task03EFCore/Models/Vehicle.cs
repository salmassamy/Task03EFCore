using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task03EFCore.Models
{
    public class Vehicle
    {
        public int Id { get; set; }
        public string? Model { get; set; }
        public int Speed { get; set; }
    }
}
