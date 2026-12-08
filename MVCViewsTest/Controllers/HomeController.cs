using System.Web.Mvc;

namespace MVCViewsTest.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home

        public ActionResult Index()
        {
            return View();
        }
        public ViewResult Register()
        {
            return View();
        }
        public ViewResult Login()
        {
            return View();
        }
        public ViewResult ForgotPassword()
        {
            return View("ForgotPwd");
        }
        public ViewResult ResetPassword()
        {
            return View("~/Views/Home/ResetPwd.cshtml");
        }
        public ViewResult Contact()
        {
            return View();
        }
        public ViewResult OurMission()
        {
            return View("~/Views/test/ourmission.cshtml");
        }
        public ViewResult About()
        {
            return View("~/views/home/about.cshtml");
        }
    }
}