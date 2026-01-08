using Microsoft.AspNetCore.Mvc;
using _243557_Design_Bio_Data_Lab_13.Models;
using _243557_Design_Bio_Data_Lab_13.Data;
using System.Linq;

namespace _243557_Design_Bio_Data_Lab_13.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;

        public HomeController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: Home Page & Student List (Index)
        public IActionResult Index()
        {
            var students = _db.Students.ToList();
            return View(students);
        }

        // GET: Bio Data (Static Page)
        public IActionResult BioData()
        {
            return View();
        }

        // GET: Registration Form (Create)
        public IActionResult Registration()
        {
            return View();
        }

        // POST: Registration Logic (Create)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Registration(Student obj)
        {
            if (ModelState.IsValid)
            {
                _db.Students.Add(obj);
                _db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(obj);
        }

        // GET: Edit Form
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0) return NotFound();

            var student = _db.Students.Find(id);
            if (student == null) return NotFound();

            return View(student);
        }

        // POST: Edit Logic (Update)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Student obj)
        {
            if (ModelState.IsValid)
            {
                _db.Students.Update(obj);
                _db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(obj);
        }

        // GET: Delete confirmation
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0) return NotFound();

            var student = _db.Students.Find(id);
            if (student == null) return NotFound();

            return View(student);
        }

        // POST: Delete confirmed
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _db.Students.Find(id);
            if (student == null) return NotFound();

            _db.Students.Remove(student);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // GET: Details (optional)
        public IActionResult Details(int? id)
        {
            if (id == null || id == 0) return NotFound();

            var student = _db.Students.Find(id);
            if (student == null) return NotFound();

            return View(student);
        }
    }
}
