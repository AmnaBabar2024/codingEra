using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Controllers
{
    public class WelcomeController : Controller
    {
        [HttpGet]
        public IActionResult Welcome()
        {
            ViewBag.welcome = "Welcome to Sigma Foods";
            return View();
        }
        public IActionResult Index()
        {
            return View();
        }
        
    }
}
