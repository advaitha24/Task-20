using EmployeeMVC.Data;
using EmployeeMVC.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace EmployeeMVC.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Employee
        public IActionResult Index()
        {
            var employees = _context.Employees.ToList();
            return View(employees);
        }

        // GET: Employee/Create
        public IActionResult Create() => View();

        // POST: Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee emp)
        {
            // Optional: Remove manual ID check if ID is auto-generated
            if (_context.Employees.Any(e => e.ID == emp.ID))
            {
                ModelState.AddModelError("ID", "ID must be unique");
            }

            if (ModelState.IsValid)
            {
                // ✅ Ensure DateTime fields have valid kind before saving
                FixDateTimes(emp);

                _context.Employees.Add(emp);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(emp);
        }

        // GET: Employee/Edit/5
        public IActionResult Edit(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null) return NotFound();
            return View(emp);
        }

        // POST: Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Employee emp)
        {
            if (!_context.Employees.Any(e => e.ID == emp.ID))
            {
                return NotFound(); // Prevent update on non-existent record
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // ✅ Ensure DateTime fields are valid before saving
                    FixDateTimes(emp);

                    _context.Employees.Update(emp);
                    _context.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Unable to save changes: {ex.Message}");
                }
            }

            return View(emp);
        }

        // GET: Employee/Delete/5
        public IActionResult Delete(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null) return NotFound();
            return View(emp);
        }

        // ✅ POST: Employee/DeleteConfirmed (fixed route)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null) return NotFound();

            _context.Employees.Remove(emp);
            _context.SaveChanges();

            // ✅ Redirect to Employee list (you can change to Home if you want)
            return RedirectToAction(nameof(Index));
        }

        // ✅ Helper: Fix unspecified DateTime kinds
        private void FixDateTimes(Employee emp)
        {
            var props = typeof(Employee).GetProperties()
                .Where(p => p.PropertyType == typeof(DateTime) || p.PropertyType == typeof(DateTime?));

            foreach (var prop in props)
            {
                var value = prop.GetValue(emp);
                if (value is DateTime dt && dt.Kind == DateTimeKind.Unspecified)
                {
                    prop.SetValue(emp, DateTime.SpecifyKind(dt, DateTimeKind.Utc));
                }
            }
        }
    }
}
