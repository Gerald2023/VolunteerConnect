using Microsoft.EntityFrameworkCore.Storage;
using System.Xml;

namespace AgileTeam3.VolunteerConnect.PL.Test
{
    [TestClass]
    public class utUser_Profile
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
            Assert.AreEqual(4, dc.tblUser_Profiles.Count());
        }



        [TestMethod]

        public void InsertTest()
        {
            // Make an entity
            tblUser_Profile entity = new tblUser_Profile();
            entity.Id = -99;
            entity.FirstName = "Sam";
            entity.LastName = "Gamgee";
            entity.Email = "SGamgee@ShireMail.com";
            entity.Password = "password999";
            //entity.ImagePath = "####";

            // Add an entity to the database
            dc.tblUser_Profiles.Add(entity);


            // Commit the changes
            int result = dc.SaveChanges();
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            // SELECT * FROM tblUser_Profiles - Use the first one.
            tblUser_Profile entity = dc.tblUser_Profiles.FirstOrDefault();

            // Change property values
            entity.FirstName = "Charlie";
            entity.LastName = "Bucket";

            int result = dc.SaveChanges();
            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public void DeleteTest()
        {
            // Select * from tblUser_Profiles where id = 4
            tblUser_Profile entity = dc.tblUser_Profiles.Where(e => e.Id == 2).FirstOrDefault();

            dc.tblUser_Profiles.Remove(entity);
            int result = dc.SaveChanges();

            Assert.AreNotEqual(result, 0);

        }

        [TestMethod]
        public void LoadByIdTest()
        {
            // Select * from tblUser_Profile where id = 4
            tblUser_Profile entity = dc.tblUser_Profiles.Where(e => e.Id == 1).FirstOrDefault();
            Assert.AreEqual(entity.Id, 1);

        }


    }
}
