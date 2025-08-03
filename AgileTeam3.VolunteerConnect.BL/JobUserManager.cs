using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AgileTeam3.VolunteerConnect.BL.Models;
using AgileTeam3.VolunteerConnect.PL;
using Microsoft.EntityFrameworkCore.Storage;

namespace AgileTeam3.VolunteerConnect.BL
{
    public class JobUserManager
    {
        public static void Insert(int joblistingId, int userId, bool rollback = false)
        {
			try
			{
				using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
				{
					tblJob_User tblJobUser = new tblJob_User();
					tblJobUser.Job_listingId = joblistingId;
					tblJobUser.UserId = userId;
					tblJobUser.Id = dc.tblJob_Users.Any() ? dc.tblJob_Users.Max(ju => ju.Id) + 1 : 1; //If there are any tblJob_Users, set the Id to the max Id + 1. Otherwise, set it to 1.

					dc.tblJob_Users.Add(tblJobUser);
					dc.SaveChanges();


                }
			}
			catch (Exception ex)
			{

				throw;
			}
        }

        public static int Update(int joblistingId, int userId, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities()) //blocked scope
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();


      

                    //Get the row that we are trying to update
                    tblJob_User entity = dc.tblJob_Users.FirstOrDefault(s => s.Job_listingId == joblistingId && s.UserId == userId);



                    if (entity != null)
                    {

                        entity.Job_listingId = joblistingId;
                        entity.UserId = userId;




                        results = dc.SaveChanges();
                    }
                    else
                    {
                        throw new Exception("Row does not exist");
                    }
                    if (rollback) transaction.Rollback();



                }
                return results;
            }
            catch (Exception)
            {

                throw;
            }


        }

        public static void Delete(int joblistingId, int userId, bool rollback = false)
        {


            try
            {
                //  int results = 0;
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
                {
                    // IDbContextTransaction transaction = null;
                    //if (rollback) transaction = dc.Database.BeginTransaction();


                    tblJob_User? tblJobUser = dc.tblJob_Users
                                                    .FirstOrDefault(s => s.Job_listingId == joblistingId
                                                     && s.UserId == userId);

                    if (tblJobUser != null)
                    {
                        dc.tblJob_Users.Remove(tblJobUser);
                        dc.SaveChanges();
                    }
                    else
                    {
                        throw new Exception("Row does not exist");
                    }
                    // if (rollback) transaction.Rollback();

                }
            }
            catch (Exception)
            {

                throw;
            }



        }
    }
}
