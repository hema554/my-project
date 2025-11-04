using Booking_System.Models;
using Microsoft.AspNetCore.Mvc;
 

namespace Booking_System.Controllers
{
    public class EventController : Controller
    {

        private readonly ApplicationDbContext _db;
        public EventController(ApplicationDbContext db) => _db = db;

        // GET: /Event
        public IActionResult Index()
        {
            var events = _db.Events
                            .OrderBy(e => e.Date)
                            .ToList();
            return View(events);
        }

        // GET: /Event/Details/5
        public IActionResult Details(int id)
        {
            var ev = _db.Events.Find(id);
            if (ev == null) return NotFound();

            int? userId = HttpContext.Session.GetInt32("UserId");
            bool hasBooked = false;

            if (userId != null)
            {
                hasBooked = _db.Bookings.Any(b => b.UserId == userId.Value && b.EventId == id);
            }

            var vm = new EventDetailsViewModel
            {
                Id = ev.Id,
                Title = ev.Title,
                Description = ev.Description,
                Date = ev.Date,
                OrganizerName = ev.OrganizerName,
                UserHasBooked = hasBooked
            };

            return View(vm);
        }

        // GET: /Event/Create
        public IActionResult Create() => View();

        // POST: /Event/Create
        [HttpPost]
        public IActionResult Create(Event ev)
        {
            if (!ModelState.IsValid) return View(ev);

            _db.Events.Add(ev);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Event/Edit/5
        public IActionResult Edit(int id)
        {
            var ev = _db.Events.Find(id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        // POST: /Event/Edit
        [HttpPost]
        public IActionResult Edit(Event ev)
        {
            if (!ModelState.IsValid) return View(ev);

            _db.Events.Update(ev);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Event/Delete/5
        public IActionResult Delete(int id)
        {
            var ev = _db.Events.Find(id);
            if (ev != null)
            {
                _db.Events.Remove(ev);
                _db.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

