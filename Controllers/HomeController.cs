using Microsoft.AspNetCore.Mvc;

namespace CollageSphere.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var hour = DateTime.Now.Hour;
            var greeting = hour < 12 ? "Good Morning" : (hour < 18 ? "Good Afternoon" : "Good Evening");
            ViewData["Greeting"] = greeting;
            ViewBag.CollegeName = "Amtics College";

            // TempData example
            TempData["Welcome"] = "Welcome to CollegeSphere - Amtics College Portal";

            return View();
        }

        public IActionResult About()
        {
            ViewBag.Description = "CollegeSphere - A modern college management system for Amtics College built with ASP.NET Core MVC";
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
