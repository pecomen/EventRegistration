using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Entities
{
    public class Invitee
    {
        public int inviteeId{ get; set; }

        public int eventId { get; set; }

        public string firstName { get; set; }

        public string lastName { get; set; }

        public string phoneNumber { get; set; }

        public string email { get; set; }

        public string status { get; set; }

        public DateTime dateCreated { get; set; }

        public DateTime dateUpdated { get; set; }

    }
}
