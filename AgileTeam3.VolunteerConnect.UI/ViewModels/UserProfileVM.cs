using AgileTeam3.VolunteerConnect.BL;
using Microsoft.SqlServer.Server;

namespace AgileTeam3.VolunteerConnect.UI.ViewModels
{
    public class UserProfileVM
    {
        public UserProfile UserProfile { get; set; }

        public List<UserType> UserTypes { get; set; } = new List<UserType>(); //This is for the dropdown list
        public List<Nonprofit_Business> Nonprofit_Businesses { get; set; } = new List<Nonprofit_Business>(); //This is for the dropdown list

        public IEnumerable<int> UserTypeIds { get; set; } //old ids. The ones that will be deleted. This is for the dropdown too

        public IEnumerable<int> NonProfitIds { get; set; } //old ids. The ones that will be deleted. This is for the dropdown too


        public UserProfileVM()
         {
           Nonprofit_Businesses = Nonprofit_BusinessManager.Load();
         }

         public UserProfileVM(int id)
         {
            UserProfile = UserProfileManager.LoadById(id);
            Nonprofit_Businesses = Nonprofit_BusinessManager.Load();// Load the list of user types
   

            UserTypeIds = UserProfile.Nonprofit_Businesses.Select(a=> a.Id);

         }

    }
}
