using Microsoft.AspNetCore.Mvc;

namespace ShuttleMonitoring.Controllers
{
    public class TrackController1 : Controller
    {
        public IActionResult Login()
        {
            return View();  
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
