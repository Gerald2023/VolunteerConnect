using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgileTeam3.VolunteerConnect.BL.Models
{
    public class Nonprofit_Business
    {
        public int Id { get; set; }
        
        [DisplayName("Nonprofit Organization")]
        public string Name { get; set; }

        public string ImagePath { get; set; }

        public List<UserProfile> UserProfiles { get; set; } = new List<UserProfile>();

    }
}
