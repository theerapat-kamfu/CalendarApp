using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CalendarApp.Models
{
    public class Next7days
    {
        public string full_date { get; set; } 
        public string full_date2 { get; set; }
        public string? title { get; set; }
        public string? type { get; set; }
        public string? startdate1 { get; set; }
        public string? starttime { get; set; }
        public string? endtime { get; set; }
        public DateTime? startdate { get; set; } 
        public string? description { get; set; }
    }
}