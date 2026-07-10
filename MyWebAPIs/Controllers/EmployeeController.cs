using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyWebAPIs.Models;
using MyWebAPIs.Repositories;

namespace MyWebAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository _repository;

        public EmployeesController(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        // GET: api/employees
        [HttpGet]
        public ActionResult<IEnumerable<Employee>> GetEmployees()
        {
            return Ok(_repository.GetAll());
        }

        // GET: api/employees/5
        [HttpGet("{id}")]
        public ActionResult<Employee> GetEmployee(int id)
        {
            var employee = _repository.GetById(id);
            if (employee == null) return NotFound($"Employee with ID {id} not found.");

            return Ok(employee);
        }

        // POST: api/employees
        [HttpPost]
        public ActionResult<Employee> CreateEmployee([FromBody] Employee employee)
        {
            if (employee == null) return BadRequest();

            var createdEmployee = _repository.Add(employee);
            return CreatedAtAction(nameof(GetEmployee), new { id = createdEmployee.Id }, createdEmployee);
        }

        // PUT: api/employees/5
        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, [FromBody] Employee employee)
        {
            if (employee == null || id != employee.Id) return BadRequest("ID mismatch.");

            var updated = _repository.Update(employee);
            if (!updated) return NotFound($"Employee with ID {id} not found.");

            return NoContent();
        }

        // DELETE: api/employees/5
        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var deleted = _repository.Delete(id);
            if (!deleted) return NotFound($"Employee with ID {id} not found.");

            return NoContent();
        }
    }
}
