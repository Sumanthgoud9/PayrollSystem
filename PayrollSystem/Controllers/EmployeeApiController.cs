using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayrollSystem.Models;
using PayrollSystem.Services;

namespace PayrollSystem.Controllers
{
    [ApiController]
    [Route("api/employees")]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public class EmployeeApiController : ControllerBase
    {
        private readonly IEmployeeService _service;

        public EmployeeApiController(IEmployeeService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var employees = _service.GetAllEmployees();
            return Ok(employees);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var employee = _service.GetEmployeeById(id);
            if (employee == null)
                return NotFound(new { message = "Employee not found." });
            return Ok(employee);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Employee model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            bool success = _service.AddEmployee(model);
            if (!success)
                return StatusCode(500, new { message = "Failed to create employee." });
            return Ok(new { message = "Employee created successfully." });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Employee model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            model.EmployeeID = id;
            bool success = _service.UpdateEmployee(model);
            if (!success)
                return NotFound(new { message = "Employee not found." });
            return Ok(new { message = "Employee updated successfully." });
        }

        [HttpDelete("{id}")]
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            bool success = _service.DeleteEmployee(id);
            if (!success)
                return NotFound(new { message = "Employee not found." });
            return Ok(new { message = "Employee deleted successfully." });
        }
    }
}