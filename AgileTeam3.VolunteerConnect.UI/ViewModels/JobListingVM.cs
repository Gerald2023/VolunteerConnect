using AgileTeam3.VolunteerConnect.BL;
using Microsoft.SqlServer.Server;

namespace AgileTeam3.VolunteerConnect.UI.ViewModels
{
    public class JobListingVM
    {
        public Job_Listing jobListing { get; set; }

        public List<Nonprofit_Business> Nonprofit_Businesses { get; set; } = new List<Nonprofit_Business>(); //This is for the dropdown list

        public IEnumerable<int> NonProfitIds { get; set; } //old ids. The ones that will be deleted. This is for the dropdown too


        public JobListingVM()
         {
           Nonprofit_Businesses = Nonprofit_BusinessManager.Load();
         }


    }
}
