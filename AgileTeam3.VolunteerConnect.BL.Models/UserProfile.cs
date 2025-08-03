using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgileTeam3.VolunteerConnect.BL.Models
{
    public class UserProfile
    {
        [DisplayName("First Name")]
        public string? FirstName { get; set; }
        [DisplayName("Last Name")]
        public string? LastName { get; set; }
        public int Id { get; set; }
        public string? Email { get; set; }
        //public string? ImagePath { get; set; }
        public string? Password { get; set; }
        
        [DisplayName("Full Name")]
        public string FullName { get { return FirstName + " " + LastName; } }
        public List<Nonprofit_Business> Nonprofit_Businesses { get; set; } = new List<Nonprofit_Business>();

       // [DisplayName("User Type")]
        public string Description { get; set; }
        public int? UserTypeId { get; set; }
        public string? ImagePath { get; set; }
        
        //public int NonprofitId { get; set; }

        [DisplayName("Nonprofit Organization")]
        public string Name { get; set; }
        // public List<UserType> UserTypes { get; set; } = new List<UserType>();
        // public string Title { get; set; }

        //public List<Job_Listing> SavedJobListings { get; set; } = new List<Job_Listing>();

    }
}   
