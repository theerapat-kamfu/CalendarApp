using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalendarApp.Models
{
    [Table("events")]
    public class Event
    {

        [Column("id")]
        public int Id { get; set; }

        [Column("title")]
        public string Title { get; set; } = string.Empty;  

        [Column("type")]
        public string Type { get; set; } = "Meeting";  

        [Column("startdate")]
        public DateTime StartDate { get; set; }

        [Column("enddate")]
        public DateTime EndDate { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("userid")]
        public int UserId { get; set; }

        [Column("status")]
        public string Status { get; set; } = "Pending";
        
        [Column("lastupdate")]
        public DateTime? LastUpdate { get; set; }
        
        

    }
}