//using Microsoft.AspNetCore.Mvc;
//using FoodDelivery.Models;
//using FoodDelivery.Models.ViewModel;
//using System.Text.Json;
//namespace FoodDelivery.Controllers
//{
//    public class CartController : Controller
//    {
//        private static List<Menu> cart = new List<Menu>();
//        [HttpPost]
//        public IActionResult AddToCart(int itemId, string itemName, decimal price)
//        {
//            // Initialize cart in session if it doesn't exist
//            if (HttpContext.Session.GetString("Cart") == null)
//            {
//                // Create a new cart with a single item
//                var cart = new List<CartViewModel>
//                {
//                     new CartViewModel
//                     {
//                        ItemId = itemId,
//                        ItemName = itemName,
//                        Price = (double)price,
//                        Quantity = 1,
//                        Subtotal = (double)price
//                     }
//                };

//                string jsonCart = JsonSerializer.Serialize(cart);
//                HttpContext.Session.SetString("Cart", jsonCart);
//            }
//            else
//            {
//                var cart = JsonSerializer.Deserialize<List<CartViewModel>>(HttpContext.Session.GetString("Cart"));

//                var existingItem = cart.FirstOrDefault(i => i.ItemId == itemId);
//                if (existingItem != null)
//                {
//                    existingItem.Quantity++;
//                    existingItem.Subtotal = existingItem.Quantity * existingItem.Price;
//                }
//                else
//                {
//                    cart.Add(new CartViewModel
//                    {
//                        ItemId = itemId,
//                        ItemName = itemName,
//                        Price = (double)price,
//                        Quantity = 1,
//                        Subtotal = (double)price
//                    });
//                }

//                // Serialize and update session
//                HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
//            }

//            TempData["Message"] = $"{itemName} added to the cart!";
//            return RedirectToAction("ViewCart");
//        }
//        //public IActionResult AddToCart(string name)
//        //{

//        //  MenuRepository menuRepo = new MenuRepository();
//        //         var menuItem = menuRepo.SearchItem(name);

//        //         if (menuItem != null)
//        //         {
//        //             cart.Add(menuItem);
//        //	TempData["Message"] = $"{menuItem.ItemName} added to cart!";
//        //}
//        //else
//        //{
//        //	TempData["Error"] = "Item not found.";
//        //}
//        //return RedirectToAction("ViewCart");

//        //}
//        [HttpPost]
//		public IActionResult UpdateCart(Cart cart)
//		{
//			CartRepository cartRep = new CartRepository();
//			try
//			{
//				cartRep.UpdateCart(cart);
//				TempData["Message"] = "Cart updated successfully!";
//			}
//			catch (Exception ex)
//			{
//				TempData["Error"] = $"Error updating cart: {ex.Message}";
//			}

//			// After updating, redirect to the cart view page
//			return RedirectToAction("ViewCart", new { cartId = cart.CartId });
//		}

//        //public IActionResult ViewCart(int? cartId)
//        //{
//        //    CartRepository cr = new CartRepository();
//        //    if (cartId.HasValue)
//        //    {
//        //        Cart cart = cr.ViewCart(cartId.Value);
//        //        return View(cart);
//        //    }
//        //    else
//        //    {
//        //        return View(cart); 
//        //    }
//        //}
//        [HttpPost]
//        public IActionResult RemoveFromCart(int itemId)
//        { 
//            string jsonCart = HttpContext.Session.GetString("Cart");
//            List<CartViewModel> cart = JsonSerializer.Deserialize<List<CartViewModel>>(jsonCart);

//            // Find and remove the item
//            var itemToRemove = cart.FirstOrDefault(i => i.ItemId == itemId);
//            if (itemToRemove != null)
//            {
//                cart.Remove(itemToRemove);
//                HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
//            }

//            TempData["Message"] = "Item removed from the cart!";
//            return RedirectToAction("ViewCart");
//        }
//        [Route("Cart/ViewByIdOrUser")]
//        public IActionResult ViewCart(int? cartId, int? userId)
//        {
//            CartRepository cr = new CartRepository();
//            if (cartId.HasValue)
//            {
//                var cart = cr.ViewCart(cartId.Value);
//                return View(cart);
//            }
//            else if (userId.HasValue)
//            {
//                var userCarts = cr.GetCartsByUserId(userId.Value); 
//                var menuRepository = new MenuRepository(); 

//                // Combine cart data with menu data
//                var cartViewModels = userCarts.Select(cart =>
//                {
//                    var menu = menuRepository.GetMenuItemById(cart.ItemId);             return new CartViewModel
//                    {
//                        CartId = cart.CartId,
//                        UserId = cart.UserId,
//                        ItemId = cart.ItemId,
//                        Quantity = cart.Quantity,
//                        ItemName = menu.ItemName,
//                        Description = menu.Description,
//                        Price = menu.Price,
//                        ImageUrl = menu.ImageUrl
//                    };
//                }).ToList();

//                return View(cartViewModels);
//            }
//            else
//            {
//                return View();
//            }
//        }
//        [Route("Cart/ViewFromSession")]
//        public IActionResult ViewCart()
//        {
//            string jsonCart = HttpContext.Session.GetString("Cart");
//            if (string.IsNullOrEmpty(jsonCart))
//            {
//                return View(new List<CartViewModel>()); // Pass empty cart
//            }

//            var cart = JsonSerializer.Deserialize<List<CartViewModel>>(jsonCart);
//            return View(cart);
//        }
//        public IActionResult Index()
//        {
//            return View();
//        }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using FoodDelivery.Models;
using FoodDelivery.Models.ViewModel;
using System.Text.Json;

namespace FoodDelivery.Controllers
{
    public class CartController : Controller
    {
        private static List<Menu> cart = new List<Menu>();

        [HttpPost]
        public IActionResult AddToCart(int itemId, string itemName, decimal price)
        {
            // Initialize cart in session if it doesn't exist
            string jsonCart = HttpContext.Session.GetString("Cart");
            List<CartViewModel> cart = string.IsNullOrEmpty(jsonCart) ? new List<CartViewModel>() : JsonSerializer.Deserialize<List<CartViewModel>>(jsonCart);

            // Check if the item already exists in the cart
            var existingItem = cart.FirstOrDefault(i => i.ItemId == itemId);
            if (existingItem != null)
            {
                existingItem.Quantity++;
                existingItem.Subtotal = existingItem.Quantity * existingItem.Price;
            }
            else
            {
                // Add new item to the cart
                cart.Add(new CartViewModel
                {
                    ItemId = itemId,
                    ItemName = itemName,
                    Price = (double)price,
                    Quantity = 1,
                    Subtotal = (double)price
                });
            }

            // Serialize and update session
            HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));

            TempData["Message"] = $"{itemName} added to the cart!";
            return RedirectToAction("ViewCart");
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int itemId)
        {
            string jsonCart = HttpContext.Session.GetString("Cart");
            List<CartViewModel> cart = JsonSerializer.Deserialize<List<CartViewModel>>(jsonCart);

            // Find and remove the item
            var itemToRemove = cart.FirstOrDefault(i => i.ItemId == itemId);
            if (itemToRemove != null)
            {
                cart.Remove(itemToRemove);
                HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
            }

            TempData["Message"] = "Item removed from the cart!";
            return RedirectToAction("ViewCart");
        }

        [HttpPost]
        public IActionResult UpdateCart(int itemId, int quantity)
        {
            string jsonCart = HttpContext.Session.GetString("Cart");
            List<CartViewModel> cart = JsonSerializer.Deserialize<List<CartViewModel>>(jsonCart);

            var existingItem = cart.FirstOrDefault(i => i.ItemId == itemId);
            if (existingItem != null)
            {
                existingItem.Quantity = quantity;
                existingItem.Subtotal = existingItem.Quantity * existingItem.Price;
                HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));

                TempData["Message"] = "Cart updated successfully!";
            }

            return RedirectToAction("ViewCart");
        }

        // This is the main method for displaying the cart
        [Route("Cart/ViewFromSession")]
        public IActionResult ViewCart()
        {
            string jsonCart = HttpContext.Session.GetString("Cart");
            List<CartViewModel> cart = string.IsNullOrEmpty(jsonCart)
                ? new List<CartViewModel>() // If the cart doesn't exist in the session, return empty
                : JsonSerializer.Deserialize<List<CartViewModel>>(jsonCart);

            return View(cart);
        }
    }
}