namespace AgileTeam3.VolunteerConnect.UI.ViewComponents
{
    public class SavedJobsComponent: ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            //get the saved jobs from the session
            if (HttpContext.Session.GetObject<SavedJobs>("savedJobs") != null)
            {
                return View(HttpContext.Session.GetObject<SavedJobs>("savedJobs"));
            }
            else
            {
                return View(new SavedJobs());
            }

        }
    }
}
