using AgileTeam3.VolunteerConnect.BL.Models;
using AgileTeam3.VolunteerConnect.PL;
using Microsoft.EntityFrameworkCore.Storage;
using System.Security.Cryptography;
using System.Text;

namespace AgileTeam3.VolunteerConnect.BL
{
    
        public class LoginFailureException : Exception
        {
            //Two constructors to handle the presence or absense of a developer thrown message
            public LoginFailureException() : base("Cannot log in with these credentials. Your IP address has been saved.")
            {

            }

            public LoginFailureException(string message) : base(message)
            {

            }
        }

        public class UserProfileManager
        {
            private static string GetHash(string password)
            {
                using (var hasher = SHA1.Create())
                {
                    var hashbytes = Encoding.UTF8.GetBytes(password);
                    return Convert.ToBase64String(hasher.ComputeHash(hashbytes));
                }
            }

            public static int DeleteAll()
            {
                try
                {
                    using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
                    {
                        dc.tblUser_Profiles.RemoveRange(dc.tblUser_Profiles.ToList());
                        return dc.SaveChanges();
                    }
                }
                catch (Exception)
                {

                    throw;
                }
            }

            public static int Insert(UserProfile user, bool rollback = false)
            {
                try
                {
                    int results = 0;

                    using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
                    {
                        IDbContextTransaction transaction = null;
                        if (rollback) transaction = dc.Database.BeginTransaction();

                        tblUser_Profile row = new tblUser_Profile();

                        row.Id = dc.tblUser_Profiles.Any() ? dc.tblUser_Profiles.Max(u => u.Id) + 1 : 1;
                        row.FirstName = user.FirstName;
                        row.LastName = user.LastName;
                        row.UserTypeId = user.UserTypeId;
                        row.Email = user.Email;
                        row.Password = GetHash(user.Password);

                        dc.tblUser_Profiles.Add(row);
                        results = dc.SaveChanges();

                        if (rollback) transaction.Rollback();

                        user.Id = row.Id;
                        return results;
                    }
                }
                catch (Exception)
                {

                    throw;
                }
            }
            public static bool Login(UserProfile user)
            {
                try
                {
                    if (!string.IsNullOrEmpty(user.Email))
                    {
                        if (!string.IsNullOrEmpty(user.Password))
                        {
                            using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
                            {
                                tblUser_Profile tblUser = dc.tblUser_Profiles.FirstOrDefault(u => u.Email == user.Email);
                                if (tblUser != null)
                                {
                                    //Valid userid

                                    if (tblUser.Password == GetHash(user.Password))
                                    {
                                        //login happened - YAY!! :) 
                                        user.Id = tblUser.Id;
                                        user.Email  = tblUser.Email;
                                        user.FirstName = tblUser.FirstName;
                                        user.LastName = tblUser.LastName;
                                        return true;
                                    }
                                    else
                                    {
                                        throw new LoginFailureException();
                                    }
                                }
                                else
                                {
                                    //Invalid userid
                                    throw new Exception("Email could not be found.");
                                }
                            }
                        }
                        else
                        {
                        throw new Exception("UserId was not set.");
                    }
                    }
                    else
                    {
                        throw new Exception("UserId was not set.");
                    }
                }
                catch (Exception)
                {

                    throw;
                }
            }

        public static List<UserProfile> Load(int? userTypeId = null)
        {
            try
            {
                List<UserProfile> list = new List<UserProfile>(); //empty list
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
                {
                    (from up in dc.tblUser_Profiles
                     join ut in dc.tblUser_Types on up.UserTypeId equals ut.Id
                     join at in dc.tblProessional_Affiliations on up.Id equals at.userId
                     join np in dc.tblNonprofit_Businesses on at.nonProfitId equals np.Id
                     where up.UserTypeId == userTypeId || userTypeId == null
                     select new
                     {
                         up.Id,
                         up.FirstName,
                         up.LastName,
                         up.Email,
                         np.Name,
                         Description = ut.Description,
                         up.Password,
                         up.UserTypeId

                     }).Distinct().ToList()
                     .ForEach(Userprofile => list.Add(new UserProfile
                      {
                         Id = Userprofile.Id,
                         FirstName = Userprofile.FirstName,
                         LastName = Userprofile.LastName,
                         Name = Userprofile.Name,
                         Email = Userprofile.Email,
                         Description = Userprofile.Description,
                         Password = Userprofile.Password,
                         UserTypeId = Userprofile.UserTypeId

                     }));
                }

                return list;
            }
            catch (Exception)
            {

                throw;
            }
        }



        public static List<UserProfile> Load2(int? userId = null)
        {
            try
            {
                List<UserProfile> list = new List<UserProfile>(); //empty list
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
                {
                    list = dc.tblUser_Profiles
                    .Where(u => userId == null || u.Id == userId)
                    .Select(userId => new UserProfile
                    {
                        Id = userId.Id,
                        FirstName = userId.FirstName,
                        LastName = userId.LastName,
                        Email = userId.Email,
                        UserTypeId = userId.UserTypeId
                    }).ToList();


                }

                return list;
            }
            catch (Exception)
            {

                throw;
            }

        }

       


        public static UserProfile LoadById(int id)
        {
            try
            {
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
                {
                    var entity = (from up in dc.tblUser_Profiles
                                  join ut in dc.tblUser_Types on up.UserTypeId equals ut.Id
                                  join at in dc.tblProessional_Affiliations on up.Id equals at.userId
                                  join np in dc.tblNonprofit_Businesses on at.nonProfitId equals np.Id
                                  where up.Id == id
                                  select new
                                  {
                                      up.Id,
                                      up.FirstName,
                                      up.LastName,                   
                                      up.Email,
                                      Description = ut.Description,
                                      Name = np.Name,
                                      up.Password,
                                      up.UserTypeId,
                                  })
                                  .FirstOrDefault();
                    if(entity != null)
                    {
                        return new UserProfile
                        {
                            Id = entity.Id,
                            FirstName = entity.FirstName,
                            LastName = entity.LastName,
                            Email = entity.Email,
                            Description = entity.Description,
                            Name = entity.Name,
                            Password = entity.Password,
                            UserTypeId = entity.UserTypeId,
                            Nonprofit_Businesses = Nonprofit_BusinessManager.Load(entity.Id)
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

        public static void Seed()
            {
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
                {
                    if (!dc.tblUser_Profiles.Any())
                    {
                        UserProfile user = new UserProfile
                        {
                            Email = "jessica.borchardt6091@fvtc.edu",
                            FirstName = "Jessica",
                            LastName = "Borchardt",
                            Password = "Password4",
                            UserTypeId = 1
                        };
                        Insert(user);

                        user = new UserProfile
                        {
                            Email = "gerald.vallejospicado3357@fvtc.edu",
                            FirstName = "Gerald",
                            LastName = "Vallejos Picado",
                            Password = "Password3",
                            UserTypeId = 2
                        };
                        Insert(user);
                    }
                }
            }

        public static int Update(UserProfile user, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities()) //blocked scope
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();


                    //Get the row that we are trying to update
                    tblUser_Profile entity = dc.tblUser_Profiles.FirstOrDefault(s => s.Id == user.Id);

                    if (entity != null)
                    {
                        entity.FirstName = user.FirstName;
                        entity.LastName = user.LastName;
                        entity.Email = user.Email;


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
        public static UserProfile LoadByIdNoRecruiter(int id)
        {
            try
            {
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
                {
                    var entity = (from up in dc.tblUser_Profiles
                                  join ut in dc.tblUser_Types on up.UserTypeId equals ut.Id
                                  where up.Id == id
                                  select new
                                  {
                                      up.Id,
                                      up.FirstName,
                                      up.LastName,
                                      up.Email,
                                      Description = ut.Description,
                                      up.Password,
                                      up.UserTypeId,
                                  })
                                  .FirstOrDefault();
                    if (entity != null)
                    {
                        return new UserProfile
                        {
                            Id = entity.Id,
                            FirstName = entity.FirstName,
                            LastName = entity.LastName,
                            Email = entity.Email,
                            Description = entity.Description,
                            Password = entity.Password,
                            UserTypeId = entity.UserTypeId,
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


    }
}

