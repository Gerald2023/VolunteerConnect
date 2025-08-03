namespace AgileTeam3.VolunteerConnect.UI.ViewComponents
{
    public class Sidebar: ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View(Nonprofit_BusinessManager.Load().OrderBy(p => p.Name));
        }
    }
}
