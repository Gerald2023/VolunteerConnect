using AgileTeam3.VolunteerConnect.BL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgileTeam3.VolunteerConnect.BL
{
    public class savedJobsManager
    {

        public static void Add(SavedJobs savedJobs ,Job_Listing job_Listing)
        {
            if (savedJobs != null)
            {

                Job_Listing currentJobListing = savedJobs.Items.FirstOrDefault(i => i.Id == job_Listing.Id);

                if (currentJobListing != null)
                {

                    currentJobListing.Quantity += 1;

                }

                else
                {
                    savedJobs.Items.Add(job_Listing);

                }

            }

        }


        public static void Remove(SavedJobs savedJobs, Job_Listing job_Listing)
        {
            if (savedJobs != null) { savedJobs.Items.Remove(job_Listing); }
        }

    }
}
