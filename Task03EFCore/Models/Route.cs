using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task03EFCore.Models
{
    public class Route
    {
        public int Id { get; set; }
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public int Distance { get; set; }
        public string? Classification { get; set; }

        public ICollection<Assigned>? Assignments { get; set; }
        public String? SourceCity { get; internal set; }
        public String? DestinationCity { get; internal set; }
    }
}
