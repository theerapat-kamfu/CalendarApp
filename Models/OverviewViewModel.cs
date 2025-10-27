using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CalendarApp.Models
{
    public class OverviewViewModel
    {
        public User SingleRow { get; set; }
        public List<Event> MultiRows { get; set; }

        public NextActivity nextactivity_s { get; set; }

        public List<Next7days> next7Days_s { get; set;}
        
    }
}