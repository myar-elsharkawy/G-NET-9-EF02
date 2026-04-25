using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_2___EF_Core.Models
{
    public class Badge
    {
        public int Id { get; set; }
        public int UniqueNo { get; set; }
        public DateTime Date { get; set; }
        public string Tier { get; set; }
    }
}
