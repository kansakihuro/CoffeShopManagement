
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CoffeShopManagement.Models;

namespace CoffeShopManagement.Controllers
{
    public class CafeTablesController : Controller
    {
        private CoffeeShopManagementDBEntities db = new CoffeeShopManagementDBEntities();

        // GET: CafeTables
        public ActionResult Index(string searchString)
        {
            var tables = db.CafeTables.Include(c => c.Area).AsQueryable();

            if (!String.IsNullOrEmpty(searchString))
            {
                tables = tables.Where(t =>
                    t.TableName.Contains(searchString) ||
                    t.TableStatus.Contains(searchString) ||
                    t.Area.AreaName.Contains(searchString));
            }

            return View(tables.ToList());
        }

        // GET: CafeTables/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            CafeTable cafeTable = db.CafeTables.Find(id);

            if (cafeTable == null)
            {
                return HttpNotFound();
            }

            return View(cafeTable);
        }

        // GET: CafeTables/Create
        public ActionResult Create()
        {
            ViewBag.AreaID = new SelectList(db.Areas, "AreaID", "AreaName");
            return View();
        }

        // POST: CafeTables/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "TableID,AreaID,TableName,TableStatus")] CafeTable cafeTable)
        {
            if (!String.IsNullOrWhiteSpace(cafeTable.TableName))
            {
                cafeTable.TableName = cafeTable.TableName.Trim();

                // Kiểm tra trùng tên bàn trong cùng khu vực
                bool isDuplicate = db.CafeTables.Any(t =>
                    t.AreaID == cafeTable.AreaID &&
                    t.TableName == cafeTable.TableName);

                if (isDuplicate)
                {
                    ModelState.AddModelError("TableName",
                        "Tên bàn đã tồn tại trong khu vực này!");
                }
            }

            if (ModelState.IsValid)
            {
                db.CafeTables.Add(cafeTable);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.AreaID = new SelectList(
                db.Areas, "AreaID", "AreaName", cafeTable.AreaID);

            return View(cafeTable);
        }

        // GET: CafeTables/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            CafeTable cafeTable = db.CafeTables.Find(id);

            if (cafeTable == null)
            {
                return HttpNotFound();
            }

            ViewBag.AreaID = new SelectList(
                db.Areas, "AreaID", "AreaName", cafeTable.AreaID);

            return View(cafeTable);
        }

        // POST: CafeTables/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "TableID,AreaID,TableName,TableStatus")] CafeTable cafeTable)
        {
            if (!String.IsNullOrWhiteSpace(cafeTable.TableName))
            {
                cafeTable.TableName = cafeTable.TableName.Trim();

                // Kiểm tra trùng tên bàn, loại trừ chính bàn đang sửa
                bool isDuplicate = db.CafeTables.Any(t =>
                    t.AreaID == cafeTable.AreaID &&
                    t.TableName == cafeTable.TableName &&
                    t.TableID != cafeTable.TableID);

                if (isDuplicate)
                {
                    ModelState.AddModelError("TableName",
                        "Tên bàn đã tồn tại trong khu vực này!");
                }
            }

            if (ModelState.IsValid)
            {
                db.Entry(cafeTable).State = EntityState.Modified;
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.AreaID = new SelectList(
                db.Areas, "AreaID", "AreaName", cafeTable.AreaID);

            return View(cafeTable);
        }

        // GET: CafeTables/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            CafeTable cafeTable = db.CafeTables.Find(id);

            if (cafeTable == null)
            {
                return HttpNotFound();
            }

            return View(cafeTable);
        }

        // POST: CafeTables/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            CafeTable cafeTable = db.CafeTables.Find(id);

            if (cafeTable == null)
            {
                return HttpNotFound();
            }

            db.CafeTables.Remove(cafeTable);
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
