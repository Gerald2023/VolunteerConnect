using Microsoft.VisualStudio.TestTools.UnitTesting;
using AgileTeam3.VolunteerConnect.BL;
using AgileTeam3.VolunteerConnect.BL.Models;
using AgileTeam3.VolunteerConnect.PL;

namespace AgileTeam3.VolunteerConnect.BL.Test
{
    [TestClass]
    public class utUserType
    {
        [TestMethod]
        public void InsertTest()
        {
            // Arrange
            int id = 0;
            string description = "Test Description";
            int expectedResults = 1; // Assuming successful insertion

            // Act
            int results = UserTypeManager.Insert(description, ref id);

            // Assert
            Assert.AreEqual(expectedResults, results);
            Assert.AreNotEqual(0, id);
        }

        [TestMethod]
        public void UpdateTest()
        {
            using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
            {

                tblUser_Type entity = dc.tblUser_Types.FirstOrDefault();

                // Change property values
                entity.Description = "";

                int result = dc.SaveChanges();
                Assert.IsFalse(result > 0);
            }
        }

            [TestMethod]
        public void DeleteTest()
        {
            using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
            {
                // Select * from tblJob_Listings where id = 4
                tblUser_Type entity = dc.tblUser_Types.Where(e => e.Id == -99).FirstOrDefault();

                int result = dc.SaveChanges();

                Assert.AreEqual(result, 0);
            }
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
            {

                tblUser_Type entity = dc.tblUser_Types.Where(e => e.Id == 2).FirstOrDefault();
                Assert.AreEqual(entity.Id, 2);
            }
        }
            [TestMethod]
        public void LoadTest()
        {
            // Act
            List<UserType> userTypes = UserTypeManager.Load();

            // Assert
            Assert.IsNotNull(userTypes);
            Assert.IsTrue(userTypes.Any());
        }
    }
}