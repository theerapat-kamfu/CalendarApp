using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CalendarApp.Models
{
    public class UpdateStatusRequest
    {
        public int event_id { get; set; }
        public string new_status { get; set; }
    }
}