using Microsoft.AspNetCore.Mvc;
using System.Numerics;
using FoodDelivery.Models;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
namespace FoodDelivery.Controllers
{
    public class MenuController : Controller
    {
        //public IActionResult MenuDetails(Menu item)
        //{
        //    HttpContext.Session.SetInt32("ItemId", item.ItemId);
        //    HttpContext.Session.SetString("ItemName", item.ItemName);
        //    HttpContext.Session.SetString("Description", item.Description);
        //    string jsonPrice = JsonSerializer.Serialize(item.Price);
        //    HttpContext.Session.SetString("Price", jsonPrice);
        //    HttpContext.Session.SetString("Availability", item.Availability);
        //    return View();
        //}
        public IActionResult Menu()
        {
            if (HttpContext.Session.GetString("UserDetails")==null)
            {
                return RedirectToAction("UserDetails","User");
            }
            MenuRepository mr = new MenuRepository();
            return View(mr.GetMenu());
        }
        [HttpPost]
        public IActionResult Search(string name)
        {
			List<Menu> menuItems;
            MenuRepository mr = new MenuRepository();
			if (string.IsNullOrEmpty(name))
			{
				menuItems = mr.GetMenu();
			}
			else
			{
				Menu menuItem = mr.SearchItem(name);
                
                if (menuItem != null)
                {
                    menuItems = new List<Menu> { menuItem };
                }
                else
                {
                    menuItems = new List<Menu>();
                    ViewBag.ErrorMessage = $"No item found with the name '{name}'.";
                }
            }
			return View("Menu", menuItems);
		}

        public IActionResult Index()
        {
			return View();
        }
    }
}
