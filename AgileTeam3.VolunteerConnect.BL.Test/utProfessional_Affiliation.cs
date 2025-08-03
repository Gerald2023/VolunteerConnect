using Microsoft.VisualStudio.TestTools.UnitTesting;
using AgileTeam3.VolunteerConnect.PL;
using System.Linq;
using Microsoft.EntityFrameworkCore.Storage;

namespace AgileTeam3.VolunteerConnect.BL.Test
{
    [TestClass]
    public class utProfessional_Affiliation
    {
        protected VolunteerConnectEntities dc;
        protected IDbContextTransaction transaction;

        [TestMethod]
        public void LoadTest()
        {
            using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
            {
                Assert.AreEqual(4, dc.tblProessional_Affiliations.Count());
            }
        }

        [TestMethod]
        public void InsertTest()
        {
            using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
            {
                // Make an entity
                tblProessional_Affiliation entity = new tblProessional_Affiliation();
             
                entity.userId = -99;
                entity.nonProfitId = -99;
                entity.Start_Date = new DateOnly();
                entity.Position = "test";



                // Commit the changes
                int result = dc.SaveChanges();
                Assert.AreEqual(0, result);

                // Comment test...
            }
        }

        [TestMethod]
        public void UpdateTest()
        {
            using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
            {
                // SELECT * FROM tblProfessional_Affiliations - Use the first one.
                tblProessional_Affiliation entity = dc.tblProessional_Affiliations.FirstOrDefault();

                // Change property values
                entity.Position = "test";

                int result = dc.SaveChanges();
                Assert.IsFalse(result > 0);
            }
        }

        [TestMethod]
        public void DeleteTest()
        {
            using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
            {
                // Select * from tblProfessional_Affiliations where id = 4
                tblProessional_Affiliation entity = dc.tblProessional_Affiliations.Where(e => e.Id == -99).FirstOrDefault();

                int result = dc.SaveChanges();

                Assert.AreNotEqual(result, 1);
            }
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
            {
                // Select * from tblProessional_Affiliation where id = 4
                tblProessional_Affiliation entity = dc.tblProessional_Affiliations.Where(e => e.Id == 4).FirstOrDefault();
                Assert.AreEqual(entity.Id, 4);
            }
        }
    }
}
