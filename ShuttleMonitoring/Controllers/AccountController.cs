using Microsoft.AspNetCore.Mvc;
using ShuttleMonitoring.Models.ViewModels.Accounts;
using Microsoft.AspNetCore.Identity;
using ShuttleMonitoring.Models;
using System.Threading.Tasks;


namespace ShuttleMonitoring.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(
            UserManager<ApplicationUser> userManager, 
            SignInManager<ApplicationUser> signInManager )
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }


        [HttpGet]
        public IActionResult Register()
        {
            return View();  
        }

        [HttpPost]  
        public async Task<IActionResult> Register(RegisterViewModel model)
        {  
            Console.WriteLine($"Password received: {model.Password}");
           

            if (!ModelState.IsValid)
                return View(model);

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
            };


            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Homepage", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }


        // GET: Login page
        [HttpGet]
        public IActionResult Index() => View();
        // POST: Handle login
        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            if (ModelState.IsValid)
                return View(model);

            var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, false, false);


            if (result.Succeeded)
            { 
                return RedirectToAction("Homepage", "Home");
            }

            ModelState.AddModelError("", "Invalid Login Attempt");
            return View(model); 
            //    {
            //    // Example: Replace with real authentication
            //    if (model.UserName == "admin" && model.Password == "1234")
            //    {
            //        return RedirectToAction("Homepage", "Home");

            //    }
               
            //    {
            //        ViewBag.ErrorMessage = "Invalid login credentials";
            //        return View(model);
            //    }
            //}
            
        }
        [HttpPost]  
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();    
            return RedirectToAction("Index","Account");   
        }
       
    }
}
