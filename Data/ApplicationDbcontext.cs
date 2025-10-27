using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CalendarApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CalendarApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<User> users { get; set; }

        public DbSet<Event> events { get; set; }

        public DbSet<NextActivity> nextActivity { get; set; }

        public DbSet<Next7days> next7days { get; set; }

        public DbSet<Approval> approval { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<NextActivity>().HasNoKey();
            modelBuilder.Entity<Next7days>().HasNoKey();
            modelBuilder.Entity<Approval>().HasNoKey();
            modelBuilder.Entity<Event>()
                .Property(e => e.StartDate)
                .HasColumnType("timestamp without time zone");
            modelBuilder.Entity<Event>()
                .Property(e => e.EndDate)
                .HasColumnType("timestamp without time zone");
        }
    }
}