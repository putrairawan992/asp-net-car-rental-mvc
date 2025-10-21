using System.Linq;
using System.Web.Mvc;
using CarRentalMvc.Models;

namespace CarRentalMvc.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CarsController : Controller
    {
        private ApplicationDbContext db = ApplicationDbContext.Create();

        public ActionResult Index() => View(db.Cars.ToList());

        public ActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Car car)
        {
            if (!ModelState.IsValid) return View(car);
            db.Cars.Add(car);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var car = db.Cars.Find(id);
            if (car == null) return HttpNotFound();
            return View(car);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Car car)
        {
            if (!ModelState.IsValid) return View(car);
            db.Entry(car).State = System.Data.Entity.EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var car = db.Cars.Find(id);
            if (car == null) return HttpNotFound();
            return View(car);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var car = db.Cars.Find(id);
            db.Cars.Remove(car);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
