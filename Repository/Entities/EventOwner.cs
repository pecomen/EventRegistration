using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Entities
{
    public class EventOwner
    {
        public int eventOwnerId { get; set; }

        public string userId { get; set; }
        public string firstname { get; set; }

        public string lastName{ get; set; }

        public string middleName { get; set; }

        public string email { get; set; }

        public string phoneNumber { get; set; }

        public string eventOwnerAddress { get; set; }

        public string eventOwnerType { get; set; }

        public DateTime dateCreated { get; set; }

        public DateTime dateUpdated { get; set; }

        







    }
}
