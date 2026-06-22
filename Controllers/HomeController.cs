using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using dotnet_cookies_sessions_mvc.Models;

namespace dotnet_cookies_sessions_mvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            ViewData["myColour"] = Request.Cookies["Colour"] ?? "red";
            return View();
        }

        [HttpPost]
        public IActionResult Index(IFormCollection form)
        {
            string newColour = form["pickedColour"].ToString() ?? "red";
            CookieOptions option = new CookieOptions();
            option.Expires = DateTime.Now.AddMinutes(10);
            Response.Cookies.Append("Colour", newColour, option);
            ViewData["myColour"] = newColour;
            return View();
        }

        public IActionResult TestCookie()
        {
            ViewData["myColour"] = Request.Cookies["Colour"] ?? "red";
            return View();
        }

        public IActionResult DeleteCookies()
        {
            Response.Cookies.Delete("Colour");
            return Redirect("/Home/Index");
        }

        public IActionResult SessionDemo()
        {
            if (HttpContext.Session.GetString("Name") == null)
            {
                ViewData["myName"] = "Not Set";
            }
            else
            {
                ViewData["myName"] = HttpContext.Session.GetString("Name"); ;
            }
            return View();
        }

        [HttpPost]
        public IActionResult SessionDemo(IFormCollection form)
        {
            string newName = form["myName"].ToString() ?? string.Empty;
            HttpContext.Session.SetString("Name", newName);
            ViewData["myName"] = newName;
            return View();
        }

        public IActionResult TestSession()
        {
            if (HttpContext.Session.GetString("Name") == null)
            {
                ViewData["myName"] = "Not Set";
            }
            else
            {
                ViewData["myName"] = HttpContext.Session.GetString("Name"); ;
            }
            return View();
        }

        public IActionResult DeleteSession()
        {
            HttpContext.Session.Clear();
            return Redirect("/Home/SessionDemo");
        }




        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
