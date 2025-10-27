using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalendarApp.Models
{
    public class Approval
    {   
        public int id { get; set; }
        public int user_id { get; set; } 
        public string username { get; set; }
        public string role { get; set; }
        public string title { get; set; }
        public string type { get; set; }
        public string? description { get; set; }
        public DateTime startdate { get; set; }
        public DateTime enddate { get; set; }
        public string status { get; set; }
        
    }
}