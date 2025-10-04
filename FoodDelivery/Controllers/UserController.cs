using Microsoft.AspNetCore.Mvc;
using FoodDelivery.Models;
using System.Text.Json;
namespace FoodDelivery.Controllers
{
    public class UserController : Controller
    {
        [HttpGet]
        public IActionResult UserDetails()
        {
            string jsonUser = HttpContext.Session.GetString("UserDetails");
            User user;
            if (!string.IsNullOrEmpty(jsonUser))
            {
                user = JsonSerializer.Deserialize<User>(jsonUser);
            }
            else
            {
                // Initialize empty user details if not found in session
                user= new User();
            }
            return View(user);
        }
        [HttpPost]
        public IActionResult UserDetails(User user)
        {
            if (ModelState.IsValid)
            {
                string jsonUser = JsonSerializer.Serialize(user);
                HttpContext.Session.SetString("UserDetails", jsonUser);
                ViewBag.Message = "User details saved successfully!";
                return RedirectToAction("Menu", "Menu");
            }
            else
            {
                ViewBag.Message = "There is a problem with user details provided.";
            }
            return View(user);
        }
        public IActionResult Index()
        {
            return View();
        }
    }

}
