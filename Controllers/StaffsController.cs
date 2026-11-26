
using System;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using CoffeShopManagement.Models;

namespace CoffeShopManagement.Controllers
{
    public class StaffsController : Controller
    {
        private CoffeeShopManagementDBEntities db =
            new CoffeeShopManagementDBEntities();

        // GET: Staffs
        public ActionResult Index(string searchString)
        {
            var staffs = db.Staffs.AsQueryable();

            if (!String.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                staffs = staffs.Where(s =>
                    s.FullName.Contains(searchString) ||
                    s.Phone.Contains(searchString) ||
                    s.Email.Contains(searchString));
            }

            return View(staffs.ToList());
        }

        // GET: Staffs/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Staff staff = db.Staffs.Find(id);

            if (staff == null)
                return HttpNotFound();

            return View(staff);
        }

        // GET: Staffs/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Staffs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(
            [Bind(Include = "FullName,Phone,Email,RoleName,IsActive")]
            Staff staff)
        {
            if (ModelState.IsValid)
            {
                db.Staffs.Add(staff);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(staff);
        }

        // GET: Staffs/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Staff staff = db.Staffs.Find(id);

            if (staff == null)
                return HttpNotFound();

            return View(staff);
        }

        // POST: Staffs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(
            [Bind(Include = "StaffID,FullName,Phone,Email,RoleName,IsActive")]
            Staff staff)
        {
            if (ModelState.IsValid)
            {
                var existingStaff = db.Staffs.Find(staff.StaffID);

                if (existingStaff == null)
                    return HttpNotFound();

                existingStaff.FullName = staff.FullName;
                existingStaff.Phone = staff.Phone;
                existingStaff.Email = staff.Email;
                existingStaff.RoleName = staff.RoleName;
                existingStaff.IsActive = staff.IsActive;

                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(staff);
        }

        // GET: Staffs/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Staff staff = db.Staffs.Find(id);

            if (staff == null)
                return HttpNotFound();

            return View(staff);
        }

        // POST: Staffs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Staff staff = db.Staffs.Find(id);

            if (staff == null)
                return HttpNotFound();

            db.Staffs.Remove(staff);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
