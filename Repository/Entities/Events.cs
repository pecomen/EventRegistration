using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Entities
{
   public class Events
    {
        public int eventId { get; set; }

        public int eventOwnerId { get; set; }

        public string title { get; set; }

        public string Description { get; set; }

        public string venue { get; set; }

        public string address { get; set; }

        public string landmark { get; set; }

        public string eventType { get; set; }

        public int expectedInvitees { get; set; }

        public DateTime startDate  { get; set; }

        public DateTime endDate { get; set; }

        public DateTime invitationStartDate { get; set; }

        public DateTime invitationEndDate { get; set; }

        public string status { get; set; }

        public string imageAssetUrl { get; set; }

        public DateTime dateCreated { get; set; }

        public DateTime dateUpdated { get; set; }
    }
}
