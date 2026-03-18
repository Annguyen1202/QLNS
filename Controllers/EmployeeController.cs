using HRMSystem.Data;
using HRMSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace QLNS_DB.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Danh sách nhân viên
        public IActionResult Index()
        {
            var employees = _context.Employees
                .Include(e => e.Department)
                .ToList();

            return View(employees);
        }

        // Trang thêm nhân viên
        public IActionResult Create()
        {
            ViewBag.Departments = _context.Departments.ToList();
            return View();
        }

        // Xử lý thêm
        [HttpPost]
        public IActionResult Create(Employee emp)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return Content("ERROR: " + string.Join(", ", errors));
            }

            _context.Employees.Add(emp);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // Sửa
        public IActionResult Edit(int id)
        {
            var emp = _context.Employees.Find(id);

            if (emp == null)
            {
                return NotFound();
            }

            ViewBag.Departments = _context.Departments.ToList();
            return View(emp);
        }

        [HttpPost]
        public IActionResult Edit(Employee emp)
        {
            if (ModelState.IsValid)
            {
                _context.Update(emp);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(emp);
        }

        // Xóa
        public IActionResult Delete(int id)
        {
            var emp = _context.Employees.Find(id);

            if (emp == null)
            {
                return NotFound();
            }

            return View(emp);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var emp = _context.Employees.Find(id);

            _context.Employees.Remove(emp);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // Chi tiết
        public IActionResult Details(int id)
        {
            var emp = _context.Employees
                .Include(e => e.Department)
                .FirstOrDefault(e => e.EmployeeId == id);

            if (emp == null)
            {
                return NotFound();
            }

            return View(emp);
        }
    }
}
