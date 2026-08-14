using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Student_Management_System.Models;

namespace Student_Management_System.Controllers

{
    [Authorize]
    public class BatchController : Controller
    {
    
        private StudentDBEntities db = new StudentDBEntities();

        // GET: Batch
        public ActionResult Index()
        {
            return View(db.BatchTBs.ToList());
        }

        // GET: Batch/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BatchTB batchTB = db.BatchTBs.Find(id);
            if (batchTB == null)
            {
                return HttpNotFound();
            }
            return View(batchTB);
        }

        // GET: Batch/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Batch/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,Batch,year")] BatchTB batchTB)
        {
            if (ModelState.IsValid)
            {
                db.BatchTBs.Add(batchTB);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(batchTB);
        }

        // GET: Batch/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BatchTB batchTB = db.BatchTBs.Find(id);
            if (batchTB == null)
            {
                return HttpNotFound();
            }
            return View(batchTB);
        }

        // POST: Batch/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,Batch,year")] BatchTB batchTB)
        {
            if (ModelState.IsValid)
            {
                db.Entry(batchTB).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(batchTB);
        }

        // GET: Batch/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BatchTB batchTB = db.BatchTBs.Find(id);
            if (batchTB == null)
            {
                return HttpNotFound();
            }
            return View(batchTB);
        }

        // POST: Batch/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            BatchTB batchTB = db.BatchTBs.Find(id);
            db.BatchTBs.Remove(batchTB);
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
