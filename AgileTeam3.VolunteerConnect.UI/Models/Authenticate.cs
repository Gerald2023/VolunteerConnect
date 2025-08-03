using AgileTeam3.VolunteerConnect.BL.Models;
using AgileTeam3.VolunteerConnect.UI.Extensions;

namespace AgileTeam3.VolunteerConnect.UI.Models
{
    public static class Authenticate
    {
        public static bool IsAuthenticated(HttpContext context)
        {
            if (context.Session.GetObject<UserProfile>("user") != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
