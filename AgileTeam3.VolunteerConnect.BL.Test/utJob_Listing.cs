using Microsoft.VisualStudio.TestTools.UnitTesting;
using AgileTeam3.VolunteerConnect.PL;
using System.Linq;

namespace AgileTeam3.VolunteerConnect.BL.Test
{
    [TestClass]
    public class utJob_Listing
    {
        [TestMethod]
        public void LoadTest()
        {
            using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
            {
                Assert.AreEqual(11, dc.tblJob_Listings.Count());
            }
        }

        [TestMethod]
        public void InsertTest()
        {
            using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
            {
                // Make an entity
                tblJob_Listing entity = new tblJob_Listing();
                entity.Id = -99;
                entity.nonProfitId = -99;
                entity.Date = new DateOnly();
                entity.Title = "Test";

                // Add an entity to the database
                dc.tblJob_Listings.Add(entity);

                // Commit the changes
                int result = dc.SaveChanges();
                Assert.AreEqual(1, result);
            }
        }

        [TestMethod]
        public void UpdateTest()
        {
            using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
            {
                // SELECT * FROM tblJob_Listings - Use the first one.
                tblJob_Listing entity = dc.tblJob_Listings.FirstOrDefault();

                // Change property values
                entity.Title = "Blah";

                int result = dc.SaveChanges();
                Assert.IsTrue(result > 0);
            }
        }

        [TestMethod]
        public void DeleteTest()
        {
            using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
            {
                // Select * from tblJob_Listings where id = 4
                tblJob_Listing entity = dc.tblJob_Listings.Where(e => e.Id == -99).FirstOrDefault();

                dc.tblJob_Listings.Remove(entity);
                int result = dc.SaveChanges();

                Assert.AreNotEqual(result, 0);
            }
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
            {
                // Select * from tblJob_Listing where id = 4
                tblJob_Listing entity = dc.tblJob_Listings.Where(e => e.Id == 4).FirstOrDefault();
                Assert.AreEqual(entity.Id, 4);
            }
        }
    }
}


