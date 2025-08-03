using AgileTeam3.VolunteerConnect.PL;
using Microsoft.EntityFrameworkCore.Storage;

namespace AgileTeam3.VolunteerConnect.BL
{
    public class Professional_AffiliationManager
    {
        public static void Insert(int userId, int nonProfitId, bool rollback = false)
        {
            try
            {
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
                {
                    tblProessional_Affiliation tblProessional_Affiliation = new tblProessional_Affiliation();
                    tblProessional_Affiliation.Id = dc.tblProessional_Affiliations.Any() ? dc.tblProessional_Affiliations.Max(sa => sa.Id) + 1 : 1;
                    tblProessional_Affiliation.userId = userId;
                    tblProessional_Affiliation.nonProfitId = nonProfitId;


                    dc.tblProessional_Affiliations.Add(tblProessional_Affiliation);
                    dc.SaveChanges();

                }

            }
            catch (Exception ex)
            {

                throw;
            }



        }

        public static int Update(int userId, int nonProfitId, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities()) //blocked scope
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();


                    //Get the row that we are trying to update
                    //tblProessional_Affiliation entity = new tblProessional_Affiliation();

                    //Get the row that we are trying to update
                    tblProessional_Affiliation entity = dc.tblProessional_Affiliations.FirstOrDefault(s => s.userId == userId && s.nonProfitId == nonProfitId);


                    //tblProessional_Affiliation entity = dc.tblProessional_Affiliations.FirstOrDefault(s => s.Id == movieGenre.Id);

                    if (entity != null)
                    {

                        entity.userId = userId;
                        entity.nonProfitId = nonProfitId;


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

        public static void Delete(int userId, int nonProfitId, bool rollback = false)
        {


            try
            {
                //  int results = 0;
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
                {
                    // IDbContextTransaction transaction = null;
                    //if (rollback) transaction = dc.Database.BeginTransaction();


                    tblProessional_Affiliation? tblProessional_Affiliation = dc.tblProessional_Affiliations
                                                    .FirstOrDefault(s => s.userId == userId
                                                     && s.nonProfitId == nonProfitId);

                    if (tblProessional_Affiliation != null)
                    {
                        dc.tblProessional_Affiliations.Remove(tblProessional_Affiliation);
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
