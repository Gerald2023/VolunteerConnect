using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgileTeam3.VolunteerConnect.BL.Models
{
    public class SavedJobs
    {
        public List<Job_Listing> Items { get; set; } = new List<Job_Listing>();

        public int NumberOfItems { get { return Items.Sum(item => item.Quantity); } }




    }
}
