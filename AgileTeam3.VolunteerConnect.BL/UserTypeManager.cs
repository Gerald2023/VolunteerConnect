using AgileTeam3.VolunteerConnect.BL.Models;
using AgileTeam3.VolunteerConnect.PL;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgileTeam3.VolunteerConnect.BL
{
    public static class UserTypeManager
    {
        public static int Insert(string description, ref int id, bool rollback = false)
        {
            try
            {
                UserType userType = new UserType();
                {
                    userType.Description = description;

                };

                int results = Insert(userType, rollback);

                //IMPORTANT - BACKFILL THE REFERENCE ID
                id = userType.Id;

                return results;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public static int Insert(UserType userType, bool rollback = false)
        {


            try
            {
                int results = 0;

                using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblUser_Type entity = new tblUser_Type();
                    entity.Id = dc.tblUser_Types.Any() ? dc.tblUser_Types.Max(s => s.Id) + 1 : 1;

                    entity.Description = userType.Description;


                    //IMPORTANT - BACK FILL THE ID
                    userType.Id = entity.Id;

                    dc.tblUser_Types.Add(entity);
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

        public static int Update(UserType userType, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities()) //blocked scope
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();


                    //Get the row that we are trying to update
                    tblUser_Type entity = dc.tblUser_Types.FirstOrDefault(s => s.Id == userType.Id);

                    if (entity != null)
                    {
                        entity.Id = userType.Id;
                        entity.Description = userType.Description;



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
                    tblUser_Type entity = dc.tblUser_Types.FirstOrDefault(f => f.Id == id);

                    if (entity != null)
                    {
                        dc.tblUser_Types.Remove(entity);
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

        public static UserType LoadById(int id)
        {
            try
            {


                using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
                {
                    tblUser_Type entity = dc.tblUser_Types.FirstOrDefault(f => f.Id == id);
                    if (entity != null)
                    {
                        return new UserType
                        {

                            Id = entity.Id,
                            Description = entity.Description,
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

        public static List<UserType> Load()
        {

            try
            {
                List<UserType> list = new List<UserType>();
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities()) // Blocked Scope
                {
                    (from f in dc.tblUser_Types
                     select new
                     {
                         f.Id,
                         f.Description

                     })
                     .ToList()
                     .ForEach(userType => list.Add(new UserType
                     {
                         Id = userType.Id,
                         Description = userType.Description,
                         UserProfiles = UserProfileManager.Load(userType.Id)
                         

                     }));
                }

                return list;
            }
            catch (Exception)
            {

                throw;
            }

        }
        public static List<UserType> LoadRecruiter()
        {

            try
            {
                List<UserType> list = new List<UserType>();
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities()) // Blocked Scope
                {
                    (from f in dc.tblUser_Types
                     where f.Id == 1
                     select new
                     {
                         f.Id,
                         f.Description

                     })
                     .ToList()
                     .ForEach(userType => list.Add(new UserType
                     {
                         Id = userType.Id,
                         Description = userType.Description,
                         UserProfiles = UserProfileManager.Load(userType.Id)


                     }));
                }

                return list;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public static List<UserType> LoadNoRecruiter()
        {

            try
            {
                List<UserType> list = new List<UserType>();
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities()) // Blocked Scope
                {
                    (from f in dc.tblUser_Types
                     where f.Id != 1
                     select new
                     {
                         f.Id,
                         f.Description

                     })
                     .ToList()
                     .ForEach(userType => list.Add(new UserType
                     {
                         Id = userType.Id,
                         Description = userType.Description,
                         UserProfiles = UserProfileManager.Load(userType.Id)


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
