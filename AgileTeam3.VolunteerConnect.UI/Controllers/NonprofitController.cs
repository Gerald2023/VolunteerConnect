using AgileTeam3.VolunteerConnect.UI.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AgileTeam3.VolunteerConnect.UI.Controllers
{
    public class NonprofitController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Title = "Nonprofit Organizations";
            return View(Nonprofit_BusinessManager.Load());
        }

        public ActionResult Details(int id)
        {
            ViewBag.Title = "Volunteer Opportunity Details";
            return View(Nonprofit_BusinessManager.LoadById(id));
        }
    }
}
