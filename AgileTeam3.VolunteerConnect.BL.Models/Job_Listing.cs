using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgileTeam3.VolunteerConnect.BL.Models
{
    public class Job_Listing
    {
        [DisplayName("Opportunity Title")]
        public string Title { get; set; }
        public int Id { get; set; }
        public int nonProfitId { get; set; }
        public DateOnly Date { get; set; }
      
        [DisplayName("Nonprofit Organization")]
        public string Name { get; set; }
        public string Location {  get; set; }
        [DisplayName("Opportunity Description")]
        public string Description { get; set; }

        [DisplayName("Image")]
        public string ImagePath { get; set; }

        public int Quantity { get; set; } = 1;

    }
}
