using System;
using System.Linq;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using CarRentalMvc.Models;

namespace CarRentalMvc.Controllers
{
    [Authorize]
    public class RentalController : Controller
    {
        private ApplicationDbContext db = ApplicationDbContext.Create();

        public ActionResult Index()
        {
            var uid = User.Identity.GetUserId();
            var rentals = db.Rentals.Where(r => r.UserId == uid).ToList();
            return View(rentals);
        }

        public ActionResult Create()
        {
            ViewBag.Cars = new SelectList(db.Cars.Where(c => c.Status == CarStatus.Available), "Id", "MakeModel");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(int carId, DateTime rentDate, DateTime returnDate)
        {
            if (returnDate < rentDate) ModelState.AddModelError("", "Return date must be after rent date.");
            var car = db.Cars.Find(carId);
            if (car == null || car.Status != CarStatus.Available) ModelState.AddModelError("", "Car not available.");
            if (!ModelState.IsValid)
            {
                ViewBag.Cars = new SelectList(db.Cars.Where(c => c.Status == CarStatus.Available), "Id", "MakeModel");
                return View();
            }
            var days = (int)Math.Ceiling((returnDate.Date - rentDate.Date).TotalDays) + 1;
            if (days < 1) days = 1;
            var total = days * car.PricePerDay;
            var rental = new Rental
            {
                CarId = car.Id,
                UserId = User.Identity.GetUserId(),
                RentDate = rentDate,
                ReturnDate = returnDate,
                TotalPrice = total
            };
            car.Status = CarStatus.Rented;
            db.Rentals.Add(rental);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Return(int id)
        {
            var r = db.Rentals.Find(id);
            if (r == null) return HttpNotFound();
            if (r.UserId != User.Identity.GetUserId() && !User.IsInRole("Admin")) return new HttpStatusCodeResult(403);
            return View(r);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReturnConfirmed(int id)
        {
            var r = db.Rentals.Find(id);
            if (r == null) return HttpNotFound();
            r.ActualReturnDate = DateTime.Now;
            var car = db.Cars.Find(r.CarId);
            car.Status = CarStatus.Available;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
