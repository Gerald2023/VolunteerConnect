using Microsoft.EntityFrameworkCore.Storage;

namespace AgileTeam3.VolunteerConnect.PL.Test
{
    [TestClass]
    public class utJob_Listing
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
            Assert.AreEqual(11, dc.tblJob_Listings.Count());
        }



        [TestMethod]

        public void InsertTest()
        {
            // Make an entity
            tblJob_Listing entity = new tblJob_Listing();
            entity.nonProfitId = -99;
            entity.Date = new DateOnly();
            entity.Title = "Test";

            // Add an entity to the database
            dc.tblJob_Listings.Add(entity);


            // Commit the changes
            int result = dc.SaveChanges();
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            // SELECT * FROM tblJob_Listings - Use the first one.
            tblJob_Listing entity = dc.tblJob_Listings.FirstOrDefault();

            // Change property values
            entity.Title = "Blah";

            int result = dc.SaveChanges();
            Assert.IsFalse(result > 0);
        }

        [TestMethod]
        public void DeleteTest()
        {
            // Select * from tblJob_Listings where id = 4
            tblJob_Listing entity = dc.tblJob_Listings.Where(e => e.Id == 2).FirstOrDefault();

            dc.tblJob_Listings.Remove(entity);
            int result = dc.SaveChanges();

            Assert.AreNotEqual(result, 0);

        }

        [TestMethod]
        public void LoadByIdTest()
        {
            // Select * from tblJob_Listing where id = 4
            tblJob_Listing entity = dc.tblJob_Listings.Where(e => e.Id == 4).FirstOrDefault();
            Assert.AreEqual(entity.Id, 4);

        }
    }
}
