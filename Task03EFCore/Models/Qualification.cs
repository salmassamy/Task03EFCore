using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task03EFCore.Models
{
    public class Qualification
    {
        public string? QualificationName { get; set; }
        public int EmployeeId { get; set; }

        public Employee? Employee { get; set; }
    }
}
