using Microsoft.EntityFrameworkCore.Storage;

namespace AgileTeam3.VolunteerConnect.PL.Test
{
    [TestClass]
    public class utNonprofit_Business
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
            Assert.AreEqual(5, dc.tblNonprofit_Businesses.Count());
        }



        [TestMethod]

        public void InsertTest()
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

        [TestMethod]
        public void UpdateTest()
        {
            // SELECT * FROM tblNonprofit_Businesses - Use the first one.
            tblNonprofit_Business entity = dc.tblNonprofit_Businesses.FirstOrDefault();

            // Change property values
            entity.Name = "test";
            

            int result = dc.SaveChanges();
            Assert.IsFalse(result > 0);
        }

        [TestMethod]
        public void DeleteTest()
        {
            // Select * from tblNonprofit_Businesses where id = 4
            tblNonprofit_Business entity = dc.tblNonprofit_Businesses.Where(e => e.Id == 2).FirstOrDefault();

            dc.tblNonprofit_Businesses.Remove(entity);
            int result = dc.SaveChanges();

            Assert.AreNotEqual(result, 0);

        }

        [TestMethod]
        public void LoadByIdTest()
        {
            // Select * from tblNonprofit_Business where id = 4
            tblNonprofit_Business entity = dc.tblNonprofit_Businesses.Where(e => e.Id == 4).FirstOrDefault();
            Assert.AreEqual(entity.Id, 4);

        }
    }
}
