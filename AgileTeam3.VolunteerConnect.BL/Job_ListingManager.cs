using AgileTeam3.VolunteerConnect.BL.Models;
using AgileTeam3.VolunteerConnect.PL;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgileTeam3.VolunteerConnect.BL
{
    public class Job_ListingManager
    {
 

        public static int Insert(Job_Listing jobListing, bool rollback = false)
        {
            try
            {
                int results = 0;

                using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblJob_Listing entity = new tblJob_Listing();

                    entity.Id = dc.tblJob_Listings.Any() ? dc.tblJob_Listings.Max(m => m.Id) + 1 : 1;


                    entity.Title = jobListing.Title;
                    entity.Date = jobListing.Date;
                    entity.nonProfitId = jobListing.nonProfitId;
                    entity.Description = jobListing.Description;
                    entity.Location = jobListing.Location;
                    

                    // IMPORTANT - BACK FILL THE ID
                    jobListing.Id = entity.Id;

                    dc.tblJob_Listings.Add(entity);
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




        public static int Update(Job_Listing jobListing, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities()) //blocked scope
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();


                    //Get the row that we are trying to update
                    tblJob_Listing entity = dc.tblJob_Listings.FirstOrDefault(m => m.Id == jobListing.Id);

                    if (entity != null)
                    {
                        entity.Title = jobListing.Title;
                        entity.nonProfitId = jobListing.nonProfitId;
                        entity.Date = jobListing.Date;
                        entity.Location = jobListing.Location;
                        entity.Description = jobListing.Description;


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
                    tblJob_Listing entity = dc.tblJob_Listings.FirstOrDefault(m => m.Id == id);

                    if (entity != null)
                    {
                        dc.tblJob_Listings.Remove(entity);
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

        public static Job_Listing LoadById(int id)
        {
            try
            {


                using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
                {
                    var entity = (from u in dc.tblJob_Listings
                               join np in dc.tblNonprofit_Businesses on u.nonProfitId equals np.Id
                               where u.Id == id
                               select new
                               {
                                   u.Id,
                                   u.nonProfitId,
                                   np.Name,
                                   np.ImagePath,
                                   u.Title,
                                   u.Date,
                                   u.Location,
                                   u.Description
                               }).FirstOrDefault();
                   
                    if (entity != null)
                    {
                        return new Job_Listing
                        {

                            Id = entity.Id,
                            Title = entity.Title,
                            nonProfitId = entity.nonProfitId,
                            Name = entity.Name,
                            Date = entity.Date,
                            Description = entity.Description,
                            Location = entity.Location
                            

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


        public static List<Job_Listing> LoadSavedJobs(int? userId = null)
        {

            var UserTest = userId;
            try
            {
                List<Job_Listing> list = new List<Job_Listing>(); //empty list
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities())
                {
                    (from ju in dc.tblJob_Users
                     join jl in dc.tblJob_Listings on ju.Job_listingId equals jl.Id
                     join nb in dc.tblNonprofit_Businesses on jl.nonProfitId equals nb.Id

                     where ju.UserId == userId || userId == null
                     select new
                     {
                         jl.Id,
                         jl.Title,
                         jl.nonProfitId,
                         nb.Name,
                         jl.Date


                     }).ToList()
                     .ForEach(jobListing => list.Add(new Job_Listing
                     {

                         Id = jobListing.Id,
                         Title = jobListing.Title,
                         nonProfitId = jobListing.nonProfitId,
                         Name = jobListing.Name,
                         Date = jobListing.Date
                     }));


                }

                return list;
            }
            catch (Exception)
            {
                throw;
            }
        }


        public static List<Job_Listing> Load(int? businessId = null)
        {

            try
            {
                List<Job_Listing> list = new List<Job_Listing>();
                using (VolunteerConnectEntities dc = new VolunteerConnectEntities()) // Blocked Scope
                {
                    (from j in dc.tblJob_Listings
                     join b in dc.tblNonprofit_Businesses on j.nonProfitId equals b.Id
                     where businessId == null || j.nonProfitId == businessId
                     select new
                     {
                         j.Id,
                         j.nonProfitId,
                         b.Name,
                         b.ImagePath,
                         j.Title,
                         j.Date,
                         j.Description,
                         j.Location
                         
                     })
                     .ToList()
                     .ForEach(job => list.Add(new Job_Listing
                     {
                         Id = job.Id,
                         nonProfitId = job.nonProfitId,
                         Name = job.Name,
                         ImagePath = job.ImagePath,
                         Title = job.Title,
                         Date = job.Date,
                         Description = job.Description,
                         Location = job.Location
                       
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
