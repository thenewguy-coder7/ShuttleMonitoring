using Microsoft.AspNetCore.Mvc;

namespace ShuttleMonitoring.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
