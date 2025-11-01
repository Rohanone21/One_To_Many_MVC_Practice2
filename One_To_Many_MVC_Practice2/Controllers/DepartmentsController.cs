using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using One_To_Many_MVC_Practice2.Data;
using One_To_Many_MVC_Practice2.Models;
using System.Linq;

namespace One_To_Many_MVC_Practice2.Controllers
{
    public class DepartmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
         
            var departments = _context.Departments
                .Include(d => d.Employees)
                .ToList();

            return View(departments);
        }

        public IActionResult Details(int? id)
        {
            if (id == null)
                return NotFound();

            var department = _context.Departments
                .Include(d => d.Employees)
                .FirstOrDefault(d => d.DepartmentId == id);

            if (department == null)
                return NotFound();

            return View(department);
        }


        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Department department)
        {
            _context.Departments.Add(department);
            _context.SaveChanges();
            return RedirectToAction("Index");

        }

        public IActionResult HighestPaidEmployeePerDepartment()
        {
            var departments = _context.Departments.Include(e => e.Employees).Select(s => new
            {
                DepartmentName = s.DepartmentName,
                HighestPaidEmployee = s.Employees.OrderByDescending(s => s.Salary).FirstOrDefault()
            });
            return View(departments);
        }

        public IActionResult DepartmentsWithMoreThanOneEmployee()
        {
            var departments = _context.Departments.Include(e => e.Employees).Where(e => e.Employees.Count() > 1).Select(s => new
            {
                DepartmentName=s.DepartmentName,
                EmployeeCount=s.Employees.Count(),
                Employees=s.Employees.ToList(),
            }).ToList();

            return View(departments);
        }


        public IActionResult DepartmentSalarySummary()
        {
            var department = _context.Departments.Include(e => e.Employees).Select(s => new
            {
                DepartmentName= s.DepartmentName,
                TotalSalary=s.Employees.Sum(s=>s.Salary),
                EmployeeCount=s.Employees.Count(),
            }).ToList();
            return View(department);


        }

        public IActionResult Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var departments=_context.Departments.Find(id);
            if(departments == null)
            {
                return NotFound();
            }
            return View(departments);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id,Department department)
        {
            if (id != department.DepartmentId)
            {
                return NotFound();
            }
           
                _context.Departments.Update(department);
                _context.SaveChanges();
                return RedirectToAction("Index");
            
            return View(department);
        }

        public IActionResult Delete(int id)
        {
            if (id == null)
            {
                return NotFound();

            }

            var departments=_context.Departments.Include(e=>e.Employees).FirstOrDefault(d=>d.DepartmentId == id);
            if (departments == null)
            {
                return NotFound();
            }
            return View(departments);

        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]

        public IActionResult DeleteConfirmed(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departments= _context.Departments.Include(e => e.Employees).FirstOrDefault(d => d.DepartmentId == id);
            if (departments == null)
            {
                return NotFound();
            }
            if (departments.Employees.Any())
            {
                _context.Employees.RemoveRange(departments.Employees);
            }

            _context.Departments.Remove(departments);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
