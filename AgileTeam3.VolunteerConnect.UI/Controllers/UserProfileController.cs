using AgileTeam3.VolunteerConnect.BL;
using AgileTeam3.VolunteerConnect.BL.Models;
using AgileTeam3.VolunteerConnect.UI.Extensions;
using AgileTeam3.VolunteerConnect.UI.Models;
using AgileTeam3.VolunteerConnect.UI.ViewModels;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AgileTeam3.VolunteerConnect.UI.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Title = "User Details";
            return View(UserProfileManager.Load());

        }

        public IActionResult Seed()
        {
            UserProfileManager.Seed();
            return View();
        }
        private void SetUser(UserProfile user)
        {

            HttpContext.Session.SetObject("user", user);
            if (user != null)
            {
                HttpContext.Session.SetObject("fullname", "Welcome " + user.FullName);

            }
            else
            {
                HttpContext.Session.SetObject("fullname", string.Empty);

            }
        }

        //clean the session
        public IActionResult Logout()
        {
            ViewBag.Title = "Logout";
            SetUser(null);
            return View();
        }

        public IActionResult Login(string returnUrl)
        {
            TempData["returnUrl"] = returnUrl;
            ViewBag.Title = "Login";
            return View();
        }


        [HttpPost]
        public IActionResult Login(UserProfile user)
        {
            try
            {
                ViewBag.Title = "User Details";
                bool result = UserProfileManager.Login(user);
                SetUser(user);

                if (TempData["returnUrl"] != null)
                    return Redirect(TempData["returnUrl"]?.ToString());

                return RedirectToAction("Browse", "User");
            }
            catch (Exception ex)
            {
                ViewBag.Title = "Login";
                ViewBag.Error = ex.Message;
                return View(user);
            }
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            ViewBag.Title = "Create User";
            UserProfileVM userProfileVM= new UserProfileVM();
            userProfileVM.UserProfile = new UserProfile();

            userProfileVM.UserTypes = UserTypeManager.LoadRecruiter(); ; // Load the list of user types
            userProfileVM.Nonprofit_Businesses = Nonprofit_BusinessManager.Load(); // Load the list of Nonprofits

            return View(userProfileVM);
        }

        // POST: UserController/Create
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult Create(UserProfileVM userProfileVM)
        {
            try
            {
                ViewBag.Title = "Create User";

                int result = UserProfileManager.Insert(userProfileVM.UserProfile); // Insert the user profile into tblUserProfile

                IEnumerable<int> newNonProfitId = new List<int>();
                if (userProfileVM.NonProfitIds != null)
                    newNonProfitId = userProfileVM.NonProfitIds;
                
                //Do the db maintence
                newNonProfitId.ToList().ForEach(a => Professional_AffiliationManager.Insert(userProfileVM.UserProfile.Id, a));
                
               
                return RedirectToAction(nameof(Login));
            }
            catch
            {
                return View();
            }
        }


        // GET: UserController/Create
        public ActionResult CreateNonRecruiter()
        {
            ViewBag.Title = "Create User";
            UserProfileVM userProfileVM = new UserProfileVM();
            userProfileVM.UserProfile = new UserProfile();

            userProfileVM.UserTypes = UserTypeManager.LoadNoRecruiter(); ; // Load the list of user types


            return View(userProfileVM);
        }

        // POST: UserController/Create
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult CreateNonRecruiter(UserProfileVM userProfileVM)
        {
            try
            {
                ViewBag.Title = "Create User";

                int result = UserProfileManager.Insert(userProfileVM.UserProfile); // Insert the user profile into tblUserProfile


                return RedirectToAction(nameof(Login));
            }
            catch
            {
                return View();
            }
        }




        public ActionResult Browse(int id)
        {   
            var authenticatedUserId = HttpContext.Session.GetObject<UserProfile>("user")?.Id;

            UserProfileManager.LoadByIdNoRecruiter(authenticatedUserId.Value);


            if (authenticatedUserId != null)
            {

                var user2 = UserProfileManager.LoadByIdNoRecruiter(authenticatedUserId.Value);
                if(user2.UserTypeId == 1)
                {
                    var user = UserProfileManager.LoadById(authenticatedUserId.Value);
                    return View(nameof(Index), new List<UserProfile> { user });
                }
                else
                {
                    var user = UserProfileManager.LoadByIdNoRecruiter(authenticatedUserId.Value);
                    return View(nameof(Index), new List<UserProfile> { user });
                }

                //2

                //return View(nameof(Index), UserProfileManager.Load(authenticatedUserId.Value).FirstOrDefault());
            }
            else
            {
                return RedirectToAction("Login", "User");
            }

        }


        // GET: UserController/Edit/5
        public ActionResult Edit(int id)
        {
            ViewBag.Title = "Edit User Information";
            return View(UserProfileManager.LoadById(id));
        }

        // POST: UserController/Edit/5
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, UserProfile user)
        {
            try
            {
                ViewBag.Title = "Edit User Information";
                UserProfileManager.Update(user);
                return RedirectToAction(nameof(Browse));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.Title = "Edit User Information";
                return RedirectToAction(nameof(Browse));
            }
        }


       

    }
}
