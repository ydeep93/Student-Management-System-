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
    public class RegistrationController : Controller
    {
        private StudentDBEntities db = new StudentDBEntities();

        // GET: Registration
        public ActionResult Index()
        {
            var registrationTBs = db.RegistrationTBs.Include(r => r.BatchTB).Include(r => r.CourseTB);
            return View(registrationTBs.ToList());
        }

        // GET: Registration/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            RegistrationTB registrationTB = db.RegistrationTBs.Find(id);
            if (registrationTB == null)
            {
                return HttpNotFound();
            }
            return View(registrationTB);
        }

        // GET: Registration/Create
        public ActionResult Create()
        {
            ViewBag.Batch_id = new SelectList(db.BatchTBs, "ID", "Batch");
            ViewBag.Course_id = new SelectList(db.CourseTBs, "ID", "Course");
            return View();
        }

        // POST: Registration/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,FullName,Email,Gender,Batch_id,Course_id,Phone,Address")] RegistrationTB registrationTB)
        {
            if (ModelState.IsValid)
            {
                db.RegistrationTBs.Add(registrationTB);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Batch_id = new SelectList(db.BatchTBs, "ID", "Batch", registrationTB.Batch_id);
            ViewBag.Course_id = new SelectList(db.CourseTBs, "ID", "Course", registrationTB.Course_id);
            return View(registrationTB);
        }

        // GET: Registration/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            RegistrationTB registrationTB = db.RegistrationTBs.Find(id);
            if (registrationTB == null)
            {
                return HttpNotFound();
            }
            ViewBag.Batch_id = new SelectList(db.BatchTBs, "ID", "Batch", registrationTB.Batch_id);
            ViewBag.Course_id = new SelectList(db.CourseTBs, "ID", "Course", registrationTB.Course_id);
            return View(registrationTB);
        }

        // POST: Registration/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,FullName,Email,Gender,Batch_id,Course_id,Phone,Address")] RegistrationTB registrationTB)
        {
            if (ModelState.IsValid)
            {
                db.Entry(registrationTB).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Batch_id = new SelectList(db.BatchTBs, "ID", "Batch", registrationTB.Batch_id);
            ViewBag.Course_id = new SelectList(db.CourseTBs, "ID", "Course", registrationTB.Course_id);
            return View(registrationTB);
        }

        // GET: Registration/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            RegistrationTB registrationTB = db.RegistrationTBs.Find(id);
            if (registrationTB == null)
            {
                return HttpNotFound();
            }
            return View(registrationTB);
        }

        // POST: Registration/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            RegistrationTB registrationTB = db.RegistrationTBs.Find(id);
            db.RegistrationTBs.Remove(registrationTB);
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
