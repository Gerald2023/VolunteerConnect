using Microsoft.VisualStudio.TestTools.UnitTesting;
using AgileTeam3.VolunteerConnect.PL;
using System.Linq;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
using AgileTeam3.VolunteerConnect.BL.Models;

namespace AgileTeam3.VolunteerConnect.BL.Test
{
    [TestClass]
    public class utUser_Profile
    {

        [TestMethod]
        public void InsertTest()
        {
            Seed();
        }

        [TestMethod]
        public void LoginSuccessfulTest()
        {
              Seed();
              Assert.IsTrue(UserProfileManager.Login(new UserProfile { Email = "jessica.borchardt6091@fvtc.edu", Password = "Password4" }));
              Assert.IsTrue(UserProfileManager.Login(new UserProfile { Email = "gerald.vallejospicado3357@fvtc.edu", Password = "Password3" }));
        }

        [TestMethod]
        public void Seed()
        {
            UserProfileManager.Seed();
        }

       
    }
}

