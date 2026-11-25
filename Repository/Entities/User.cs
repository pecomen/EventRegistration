using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Entities
{
    public class User
    {
        public Guid userId { get; set; }
        public string userName { get; set; }

        public string password { get; set; }

        public string email { get; set; }
        public string phoneNumber { get; set; }

        public DateTime? lastLoginDate { get; set; }

        public bool verified { get; set; }

        public DateTime? dateUpdated { get; set; }

        public DateTime? dateCreated { get; set; }

    }
}
