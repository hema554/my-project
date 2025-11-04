using Booking_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Booking_System.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _db;
        public BookingController(ApplicationDbContext db) => _db = db;

        // GET: /Booking/Book/5
        public IActionResult Book(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            bool already = _db.Bookings.Any(b => b.UserId == userId.Value && b.EventId == id);
            if (!already)
            {
                _db.Bookings.Add(new Booking { UserId = userId.Value, EventId = id });
                _db.SaveChanges();
            }

            return RedirectToAction(nameof(MyBookings));
        }

        // GET: /Booking/MyBookings
        public IActionResult MyBookings()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var myBookings = _db.Bookings
                                .Include(b => b.Event)
                                .Where(b => b.UserId == userId.Value)
                                .OrderBy(b => b.Event!.Date)
                                .ToList();

            return View(myBookings);
        }
    }
}
