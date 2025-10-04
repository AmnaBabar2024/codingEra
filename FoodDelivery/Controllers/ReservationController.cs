using FoodDelivery.Models;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Controllers
{
    public class ReservationController : Controller
    {
		

		[HttpGet]
		public IActionResult CreateReservation()
		{
			return View();
		}

		[HttpPost]
		public IActionResult CreateReservation(Reservation reservation)
		{
            ReservationRepository resrvRepo = new ReservationRepository();
            try
            {
                resrvRepo.CreateReservation(reservation);
                string ticketNum = "Ticket-" + reservation.ResrvId.ToString("D5");
                HttpContext.Session.SetString("TicketNumber", ticketNum);
                TempData["TicketNumber"] = ticketNum; // Ensure the correct TempData
                return RedirectToAction("ReservationConfirmation");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred: {ex.Message}";
                return View();
            }
        }
		[HttpGet]
        public IActionResult ReservationConfirmation()
        {
            string ticketNum = HttpContext.Session.GetString("TicketNumber");

            if (string.IsNullOrEmpty(ticketNum))
            {
                TempData["Error"] = "No ticket number found. Please try again.";
                return RedirectToAction("CreateReservation");
            }

            ViewBag.TicketNumber = ticketNum;
            return View();
        }
        [HttpPost]
		public IActionResult Cancel(int reservationId)
		{
			ReservationRepository rsv = new ReservationRepository(); 
			try
			{
				rsv.CancelReservation(reservationId);
				TempData["Message"] = "Reservation cancelled successfully!";
			}
			catch (Exception ex)
			{
				TempData["Error"] = $"An error occurred: {ex.Message}";
			}

			return RedirectToAction("Welcome", "Welcome");
		}
		public IActionResult Index()
		{
			return View();
		}
	}
}