using Microsoft.EntityFrameworkCore;
using Repository.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class EventsRegistrationDbcontext : DbContext
    {
        public EventsRegistrationDbcontext(DbContextOptions<EventsRegistrationDbcontext> options) : base(options)
        {
        }

        public DbSet<User> users { get; set; }
       // public  DbSet<Events> events { get; set; }

        public DbSet<EventOwner> eventsOwner { get; set; }

        //public DbSet<Invitee> invitee { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
