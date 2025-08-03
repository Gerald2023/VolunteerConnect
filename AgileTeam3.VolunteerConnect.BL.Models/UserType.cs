using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgileTeam3.VolunteerConnect.BL.Models
{
    public class UserType
    {

        public int Id { get; set; }

        public string? Description { get; set; }
        public List<UserProfile> UserProfiles { get; set; } = new List<UserProfile>();
    }
}
