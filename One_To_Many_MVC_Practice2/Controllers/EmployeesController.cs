using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using One_To_Many_MVC_Practice2.Data;
using One_To_Many_MVC_Practice2.Models;
using System.Linq;

namespace One_To_Many_MVC_Practice2.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Include Department data to avoid null references
            var employees = _context.Employees
                .Include(e => e.Department)
                .ToList();

            // ✅ LINQ Query 1: IT Department Employees
            var itDeptEmployees = employees
                .Where(e => e.Department.DepartmentName == "IT")
                .ToList();

            // ✅ LINQ Query 2: Employees with Salary > 55000
            var highSalaryEmployees = employees
                .Where(e => e.Salary > 55000)
                .ToList();

            // ✅ LINQ Query 3: Group employees by Department
            var groupByDept = employees
                .GroupBy(e => e.Department.DepartmentName)
                .Select(g => new
                {
                    Department = g.Key,
                    Count = g.Count()
                })
                .ToList();

            // Store in ViewBag
            ViewBag.ITDeptEmployees = itDeptEmployees;
            ViewBag.HighSalary = highSalaryEmployees;
            ViewBag.GroupByDept = groupByDept;

            return View(employees);
        }

        public IActionResult Details(int id)
        {
            var emp = _context.Employees
                .Include(e => e.Department)
                .FirstOrDefault(e => e.EmployeeId == id);

            if (emp == null)
                return NotFound();

            return View(emp);
        }

        public IActionResult Create()
        {

            ViewBag.DepartmentId = new SelectList(_context.Departments, "DepartmentId", "DepartmentName");
            return View();

        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Create(Employee employee)
        {

            _context.Employees.Add(employee);
            _context.SaveChanges();
            return RedirectToAction("Index");


            ViewBag.DepartmentId = new SelectList(_context.Departments, "DepartmentId", "DepartmentName", employee.DepartmentId);
            return View(employee);
        }

        public IActionResult GroupByDepartment()
        {
            var employees = _context.Employees.Include(d => d.Department).GroupBy(d => d.Department.DepartmentName).Select(s => new
            {
                Department = s.Key,
                Employees = s.ToList(),
                Count = s.Count()
            });
            return View(employees);
        }


        public IActionResult Top3HighestPaidEmployees()
        {
            var employees = _context.Employees.Include(d => d.Department).GroupBy(d => d.Department.DepartmentName).Select(s => new
            {
                Name = s.Key,
                TopEmployees = s.OrderByDescending(s => s.Salary).Take(3).ToList()

            }).ToList();

            return View(employees);
        }
        public IActionResult AverageSalaryByDepartment()
        {
            var averageEmployeeSalary = _context.Employees.Include(d => d.Department).GroupBy(d => d.Department.DepartmentName).Select(s => new
            {
                DepartmentName = s.Key,
                AverageSalary = s.Average(s => s.Salary),
                EmployeeCount = s.Count(),
            });

            return View(averageEmployeeSalary);
        }

        public IActionResult Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var employees = _context.Employees.Find(id);
            if (employees == null)
            {
                return NotFound();
            }

            ViewBag.DepartmentId = new SelectList(_context.Departments, "DepartmentId", "DepartmentName", employees.DepartmentId);
            return View(employees);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Employee employee)
        {
            if (id != employee.EmployeeId)
            {
                return BadRequest();
            }

            try
            {
                _context.Employees.Update(employee);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Employees.Any(e => e.EmployeeId == employee.EmployeeId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            ViewBag.DepartmentId = new SelectList(_context.Departments, "DepartmentId", "DepartmentName", employee.DepartmentId);
            return View(employee);

        }

        public IActionResult Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employees = _context.Employees.Include(d => d.Department).FirstOrDefault(e => e.EmployeeId == id);
            if (employees == null)
            {
                return NotFound();
            }
            return View(employees);

        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var employees = _context.Employees.Find(id);
            if (employees != null)
            {
                _context.Employees.Remove(employees);
                _context.SaveChanges();
               

            }

            return RedirectToAction("Index");
        }
    }
}