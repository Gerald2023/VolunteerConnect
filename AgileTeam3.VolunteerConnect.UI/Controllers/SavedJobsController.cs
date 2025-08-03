using AgileTeam3.VolunteerConnect.BL.Models;
using Microsoft.AspNetCore.Mvc;


namespace AgileTeam3.VolunteerConnect.UI.Controllers
{
    public class SavedJobsController : Controller
    {
        SavedJobs savedJobs;
        /*        public IActionResult Index()
                {
                    ViewBag.Title = "Saved Jobs";

                    savedJobs = GetSavedJobs();

                    return View(savedJobs);
                }*/

        public IActionResult Index()
        {
            var authenticatedUserId = HttpContext.Session.GetObject<UserProfile>("user")?.Id;

            if (authenticatedUserId != null)
            {
                var savedJobListings = Job_ListingManager.LoadSavedJobs(authenticatedUserId.Value);
                return View(savedJobListings);
            }
            else
            {
                return RedirectToAction("Login", "User");
            }
        }

        private SavedJobs GetSavedJobs()
        {
            if(HttpContext.Session.GetObject<SavedJobs>("savedJobs") != null)
            {
                return HttpContext.Session.GetObject<SavedJobs>("savedJobs");
            }
            else
            {
                return new SavedJobs();
            }
        }

        public IActionResult Add(int id)
        {
            var authenticatedUserId = HttpContext.Session.GetObject<UserProfile>("user")?.Id;

            Job_Listing jobListing = Job_ListingManager.LoadById(id); // get the existing id


            // Extracting the ID from the jobListing object

            var jobListingId = jobListing.Id;

            if (authenticatedUserId != null)
            {
                JobUserManager.Insert(jobListingId, authenticatedUserId.Value);


                savedJobs = GetSavedJobs();
                savedJobsManager.Add(savedJobs, jobListing); // removes from the savedJobs

                HttpContext.Session.SetObject("savedJobs", savedJobs); // reset the session
                return RedirectToAction(nameof(Index), "jobListing"); // stay on the index page to add a jobListing
               

            }

            else
            {
                return RedirectToAction("Login", "User"); //To Do: fix this redirect to action
            }
        }

        private IActionResult InsertIntoTable(int id)
        {
            var authenticatedUserId = HttpContext.Session.GetObject<UserProfile>("user")?.Id;

            var jobListing = Job_ListingManager.LoadById(id);

            // Extracting the ID from the jobListing object
            var jobListingId = jobListing.Id;

            if (authenticatedUserId != null)
            {
                try
                {
                    JobUserManager.Insert(jobListingId, authenticatedUserId.Value);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ViewBag.Error = ex.Message;
                    return RedirectToAction(nameof(Index)); // Redirect to an error page or index page
                }
            }
            else
            {
                return RedirectToAction("Login", "User");
            }

        }

        public ActionResult Details(int id)
        {
            ViewBag.Title = "Volunteer Opportunity Details";
            return View(Job_ListingManager.LoadById(id));
        }



            [HttpPost]
            public IActionResult Delete(int id, Job_Listing job_Listing)
            {
                var authenticatedUserId = HttpContext.Session.GetObject<UserProfile>("user")?.Id;

                if (authenticatedUserId != null)
                {
                    try
                    {
                        JobUserManager.Delete(id, authenticatedUserId.Value);
                        return RedirectToAction(nameof(Index));
                    }
                    catch (Exception ex)
                    {
                    ViewBag.Title = "Delete " + job_Listing.Description;
                    ViewBag.Error = ex.Message;
                    return View(job_Listing);
                        //return RedirectToAction(nameof(Index)); // Redirect to an error page or index page
                    }
                }
                else
                {
                    return RedirectToAction("Login", "User");
                }
            }
        


    }
}
