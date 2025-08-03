using Microsoft.VisualStudio.TestTools.UnitTesting;
using AgileTeam3.VolunteerConnect.PL;
using System.Linq;

namespace AgileTeam3.VolunteerConnect.BL.Test
{
    [TestClass]
    public class utNonprofit_Business
    {
        [TestMethod]
        public void LoadTest()
        {
            using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
            {
                Assert.AreEqual(5, dc.tblNonprofit_Businesses.Count());
            }
        }

        [TestMethod]
        public void InsertTest()
        {
            using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
            {
                // Make an entity
                tblNonprofit_Business entity = new tblNonprofit_Business();
                entity.Id = -99;
                entity.Name = "test";
                entity.ImagePath = "####";

                // Add an entity to the database
                dc.tblNonprofit_Businesses.Add(entity);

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
                // SELECT * FROM tblNonprofit_Businesses - Use the first one.
                tblNonprofit_Business entity = dc.tblNonprofit_Businesses.FirstOrDefault();

                // Change property values
                entity.Name = "test";

                int result = dc.SaveChanges();
                Assert.IsFalse(result > 0);
            }
        }

        [TestMethod]
        public void DeleteTest()
        {
            using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
            {
                // Select * from tblNonprofit_Businesses where id = 4
                tblNonprofit_Business entity = dc.tblNonprofit_Businesses.Where(e => e.Id == -99).FirstOrDefault();

                dc.tblNonprofit_Businesses.Remove(entity);
                int result = dc.SaveChanges();

                Assert.AreNotEqual(result, 0);
            }
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
            {
                // Select * from tblNonprofit_Business where id = 4
                tblNonprofit_Business entity = dc.tblNonprofit_Businesses.Where(e => e.Id == 4).FirstOrDefault();
                Assert.AreEqual(entity.Id, 4);
            }
        }
    }
}

