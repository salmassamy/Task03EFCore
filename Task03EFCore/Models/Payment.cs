using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task03EFCore.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
    }
}
