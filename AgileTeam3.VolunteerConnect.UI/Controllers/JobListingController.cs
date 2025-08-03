using AgileTeam3.VolunteerConnect.BL.Models;
using AgileTeam3.VolunteerConnect.UI.Models;
using AgileTeam3.VolunteerConnect.UI.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;

namespace AgileTeam3.VolunteerConnect.UI.Controllers
{
    public class JobListingController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Title = "Volunteer Opportunities";
            return View(Job_ListingManager.Load());
        }

        //Filter the list of jobs based on the business

        public IActionResult Browse(int id)
        {
            var results = Nonprofit_BusinessManager.LoadById(id);
            ViewBag.Title = "Volunteer Opportunites for " + results.Name;
            return View(nameof(Index), Job_ListingManager.Load(id));
        }


        public ActionResult Details(int id)
        {
            ViewBag.Title = "Volunteer Opportunity Details";
            return View(Job_ListingManager.LoadById(id));
        }


        // GET: DirectorController/Create
        public ActionResult Create()
        {
            ViewBag.Title = "Create Volunteer Opportunity";

            JobListingVM jobListingVM = new JobListingVM();
            jobListingVM.jobListing = new Job_Listing();


            jobListingVM.Nonprofit_Businesses = Nonprofit_BusinessManager.Load2(); // Load the list of Nonprofits



            return View(jobListingVM);

        }

        // POST: DirectorController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(JobListingVM jobListingVM)
        {
            try
            {
                int result = Job_ListingManager.Insert(jobListingVM.jobListing);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.Title = "Create Volunteer Opportunity";
                return View();
            }
        }





    }
}