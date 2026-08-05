using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;        // ← add this using
using PayrollSystem.Models;
using PayrollSystem.Services;

namespace PayrollSystem.Controllers
{
    [Authorize]       // ← add this — protects ALL actions in this controller
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public IActionResult Index()
        {
            var employees = _employeeService.GetAllEmployees();
            return View(employees);
        }

        public IActionResult Create()
        {
            var departments = _employeeService.GetAllDepartments();
            ViewBag.Departments = new SelectList(departments, "DepartmentID", "DepartmentName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee model)
        {
            if (ModelState.IsValid)
            {
                bool success = _employeeService.AddEmployee(model);
                if (success)
                {
                    TempData["Success"] = "Employee added successfully!";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Something went wrong. Please try again.");
            }

            var departments = _employeeService.GetAllDepartments();
            ViewBag.Departments = new SelectList(departments, "DepartmentID", "DepartmentName");
            return View(model);
        }

        public IActionResult Edit(int id)
        {
            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null) return NotFound();

            var departments = _employeeService.GetAllDepartments();
            ViewBag.Departments = new SelectList(departments, "DepartmentID", "DepartmentName", employee.DepartmentID);
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Employee model)
        {
            if (ModelState.IsValid)
            {
                bool success = _employeeService.UpdateEmployee(model);
                if (success)
                {
                    TempData["Success"] = "Employee updated successfully!";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Something went wrong. Please try again.");
            }

            var departments = _employeeService.GetAllDepartments();
            ViewBag.Departments = new SelectList(departments, "DepartmentID", "DepartmentName", model.DepartmentID);
            return View(model);
        }

        // Only Admin can delete
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            bool success = _employeeService.DeleteEmployee(id);
            if (success)
                TempData["Success"] = "Employee removed successfully!";
            else
                TempData["Error"] = "Could not remove employee.";

            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null) return NotFound();
            return View(employee);
        }
    }
}