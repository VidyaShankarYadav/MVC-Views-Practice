using System.Collections.Generic;
using System.Web.Mvc;
namespace MVCDataTransfer.Controllers
{
    public class HomeController : Controller
    {
        public ViewResult Index1(int? id, string Name, double? Price)
        {
            ViewData["id"] = id;
            ViewData["Name"] = Name;
            ViewData["Price"] = Price;
            return View();
        }
        public ViewResult Index2(int? id, string Name, double? Price)
        {
            ViewBag.id = id;
            ViewBag.Name = Name;
            ViewBag.Price = Price;
            return View();
        }
        public ViewResult Display2()
        {
            List<string> Colors = new List<string> { "Red", "Blue", "Pink", "Black", "White", "Green", "Purple", "Yellow" };
            ViewBag.Colors = Colors;
            return View();
        }
        
    }
}