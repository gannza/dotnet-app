using Microsoft.AspNetCore.Mvc;
using EmployeeApp.Services;
using EmployeeApp.Models;
using System.Collections.Generic;

namespace EmployeeApp.Controllers
{
    [ApiController]
    [Route("api/employees")]  // Changed from "employee" to "employees"
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeService _service;

        public EmployeeController(EmployeeService service)
        {
            _service = service;
        }

        // GET: api/employees
        [HttpGet]
        public ActionResult<IEnumerable<Employee>> GetAll()
        {
            var employees = _service.GetAllEmployees();
            return Ok(employees);
        }

        // GET: api/employee/{id}
        [HttpGet("{id}")]
        public ActionResult<Employee> GetById(string id)
        {
            var employee = _service.GetEmployeeById(id);
            if (employee == null) return NotFound();
            return Ok(employee);
        }
    }
}
