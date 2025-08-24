using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace abcretailapp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _config;
        public HomeController(IConfiguration config) => _config = config;

        public IActionResult Index()
        {
            ViewBag.AppTitle = _config["Branding:AppTitle"];
            ViewBag.StudentNumber = _config["Branding:StudentNumber"];
            ViewBag.ModuleCode = _config["Branding:ModuleCode"];
            return View();
        }
    }
}
