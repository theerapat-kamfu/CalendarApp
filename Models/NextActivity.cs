using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CalendarApp.Models
{
    public class NextActivity
    {
        public string title { get; set; }
        public string type { get; set; }
        public DateTime startdate { get; set; } 
        public string startdate1 { get; set; } 
        public string starttime { get; set; }  
        public string endtime { get; set; }    
        
        public string? description { get; set; }
    }
}