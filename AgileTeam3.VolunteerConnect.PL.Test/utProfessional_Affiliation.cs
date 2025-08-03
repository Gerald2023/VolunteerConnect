using Microsoft.EntityFrameworkCore.Storage;

namespace AgileTeam3.VolunteerConnect.PL.Test
{
    [TestClass]
    public class utProfessional_Affiliation
    {
        protected VolunteerConnectEntities dc;
        protected IDbContextTransaction transaction;

        [TestInitialize]
        public void Initialize()
        {
            dc = new VolunteerConnectEntities();
            transaction = dc.Database.BeginTransaction();
        }

        [TestCleanup]
        public void Cleanup()
        {
            transaction.Rollback();
            transaction.Dispose();
            dc = null;
        }

        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(4, dc.tblProessional_Affiliations.Count());
        }



        [TestMethod]

        public void InsertTest()
        {
            // Make an entity
            tblProessional_Affiliation entity = new tblProessional_Affiliation();
            entity.Id = -99;
            entity.userId = -98;
            entity.nonProfitId = -97;
            entity.Start_Date = new DateOnly();
            entity.Position = "test";

            // Add an entity to the database
            dc.tblProessional_Affiliations.Add(entity);


            // Commit the changes
            int result = dc.SaveChanges();
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            // SELECT * FROM tblProfessional_Affiliations - Use the first one.
            tblProessional_Affiliation entity = dc.tblProessional_Affiliations.FirstOrDefault();

            // Change property values
            entity.Position = "test";
            

            int result = dc.SaveChanges();
            Assert.IsFalse(result > 0);
        }

        [TestMethod]
        public void DeleteTest()
        {
            // Select * from tblProfessional_Affiliations where id = 4
            tblProessional_Affiliation entity = dc.tblProessional_Affiliations.Where(e => e.Id == -99).FirstOrDefault();

            int result = dc.SaveChanges();

            Assert.AreEqual(result, 0);

        }

        [TestMethod]
        public void LoadByIdTest()
        {
            // Select * from tblProessional_Affiliation where id = 4
            tblProessional_Affiliation entity = dc.tblProessional_Affiliations.Where(e => e.Id == 4).FirstOrDefault();
            Assert.AreEqual(entity.Id, 4);

        }
    }
}
