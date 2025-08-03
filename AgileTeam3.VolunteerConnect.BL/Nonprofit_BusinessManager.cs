using Microsoft.EntityFrameworkCore.Storage;
using AgileTeam3.VolunteerConnect.BL.Models;
using AgileTeam3.VolunteerConnect.PL;

namespace AgileTeam3.VolunteerConnect.BL
{
    public static class Nonprofit_BusinessManager
    {
        public static int Insert(string name, string imagepath,ref int id, bool rollback = false)
        {
            try
            {
                Nonprofit_Business nonprofit_Business = new Nonprofit_Business();
                {
                    nonprofit_Business.Name = name;
                    nonprofit_Business.ImagePath = imagepath;



                };

                int results = Insert(nonprofit_Business, rollback);

                //IMPORTANT - BACKFILL THE REFERENCE ID
                id = nonprofit_Business.Id;

                return results;
            }
            catch (Exception)
            {
                throw;
            }

        }

        public static int Insert(Nonprofit_Business nonprofit_Business, bool rollback = false)
        {


            try
            {
                int results = 0;

                using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblNonprofit_Business entity = new tblNonprofit_Business();
                    entity.Id = dc.tblNonprofit_Businesses.Any() ? dc.tblNonprofit_Businesses.Max(s => s.Id) + 1 : 1;

                    entity.Name = nonprofit_Business.Name;

                    foreach (UserProfile userProfile in nonprofit_Business.UserProfiles)
                    {
                        results += UserProfileManager.Insert(userProfile, rollback);
                    }


                    //IMPORTANT - BACK FILL THE ID
                    nonprofit_Business.Id = entity.Id;

                    dc.tblNonprofit_Businesses.Add(entity);
                    results = dc.SaveChanges();

                    if (rollback) transaction.Rollback();
                }

                return results;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int Update(Nonprofit_Business nonprofit_Business, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities()) //blocked scope
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();


                    //Get the row that we are trying to update
                    tblNonprofit_Business entity = dc.tblNonprofit_Businesses.FirstOrDefault(s => s.Id == nonprofit_Business.Id);

                    if (entity != null)
                    {
                        entity.Id = nonprofit_Business.Id;
                        entity.Name = nonprofit_Business.Name;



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


        public static int Delete(int id, bool rollback = false)
        {


            try
            {
                int results = 0;
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities()) //blocked scope
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();


                    //Get the row that we are trying to delete
                    tblNonprofit_Business entity = dc.tblNonprofit_Businesses.FirstOrDefault(g => g.Id == id);

                    if (entity != null)
                    {
                        dc.tblNonprofit_Businesses.Remove(entity);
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

        public static Nonprofit_Business LoadById(int id)
        {
            try
            {


                using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
                {
                    tblNonprofit_Business entity = dc.tblNonprofit_Businesses.FirstOrDefault(g => g.Id == id);
                    if (entity != null)
                    {
                        return new Nonprofit_Business
                        {

                            Id = entity.Id,
                            Name = entity.Name,
                            ImagePath = entity.ImagePath,
                            UserProfiles = UserProfileManager.Load(entity.Id)

                        };
                    }
                    else
                    {
                        throw new Exception();
                    }
                }

            }
            catch (Exception)
            {

                throw;
            }
        }

        public static List<Nonprofit_Business> Load(int UserId)
        {

            try
            {
                List<Nonprofit_Business> list = new List<Nonprofit_Business>();
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities()) // Blocked Scope
                {
                    (from np in dc.tblNonprofit_Businesses
                     join pa in dc.tblProessional_Affiliations on np.Id equals pa.nonProfitId
                     where pa.userId == UserId
                     select new
                     {
                         np.Id,
                         np.Name,
                         np.ImagePath

                     })
                     .ToList()
                     .ForEach(nonprofit_Business => list.Add(new Nonprofit_Business
                     {
                         Id = nonprofit_Business.Id,
                         Name = nonprofit_Business.Name,
                         ImagePath =nonprofit_Business.ImagePath,
                         UserProfiles = UserProfileManager.Load(nonprofit_Business.Id)

                     }));
                }

                return list;
            }
            catch (Exception)
            {

                throw;
            }

        }


        public static List<Nonprofit_Business> Load()
        {

            try
            {
                List<Nonprofit_Business> list = new List<Nonprofit_Business>();
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities()) // Blocked Scope
                {
                    (from g in dc.tblNonprofit_Businesses
                     select new
                     {
                         g.Id,
                         g.Name,
                         g.ImagePath

                     })
                     .ToList()
                     .ForEach(nonprofit_Business => list.Add(new Nonprofit_Business
                     {
                         Id = nonprofit_Business.Id,
                         Name = nonprofit_Business.Name,
                         ImagePath = nonprofit_Business.ImagePath,
                         UserProfiles = UserProfileManager.Load(nonprofit_Business.Id)

                     }));
                }

                return list;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public static List<Nonprofit_Business> Load2()
        {

            try
            {
                List<Nonprofit_Business> list = new List<Nonprofit_Business>();
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities()) // Blocked Scope
                {
                    (from g in dc.tblNonprofit_Businesses
                     select new
                     {
                         g.Id,
                         g.Name,
                         g.ImagePath

                     })
                     .ToList()
                     .ForEach(nonprofit_Business => list.Add(new Nonprofit_Business
                     {
                         Id = nonprofit_Business.Id,
                         Name = nonprofit_Business.Name,
                         ImagePath = nonprofit_Business.ImagePath,

                     }));
                }

                return list;
            }
            catch (Exception)
            {

                throw;
            }

        }

    }
}
