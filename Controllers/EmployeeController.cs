using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;
using WebAPITask.Data;
using WebAPITask.DTO;
using WebAPITask.Models;
using Microsoft.AspNetCore.Authorization;


namespace WebAPITask.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/employees")]
    public class EmployeeController : ControllerBase
    {


        private readonly ILogger<EmployeeController> _logger;

        public EmployeeController(ILogger<EmployeeController> logger)
        {
            _logger = logger;
        }

        [Authorize(Roles = "viewer, standard, admin")]
        [HttpGet]
        public ActionResult<List<Employee>> GetAllEmployees() => RegistryService.GetAllEmployees();

        [Authorize(Roles = "viewer, standard, admin")]
        [HttpGet("{id}")]
        public ActionResult<EmployeeDetailsDTO> GetEmployee(int id)
        {
            var employee = RegistryService.GetEmployee(id);

            if (employee == null)
                return NotFound();

            var department = RegistryService.GetDepartment(employee.DepartmentId);
            if (department == null)
                return NotFound("Department not found");

            var dto = new EmployeeDetailsDTO
            {
                Id = employee.Id,
                DepartmentId = employee.DepartmentId,
                Email = employee.Email,
                LastName = employee.LastName,
                FirstName = employee.FirstName,
                DepartmentName = department.Name
            };

            return Ok(dto);
         
        }

        [Authorize(Roles = "standard, admin")]
        [HttpPost]
        public IActionResult CreateEmployee(CreateEmployeeDTO dto)
        {
            var employee = new Employee
            {
                DepartmentId = dto.DepartmentId,
                Email = dto.Email,
                LastName = dto.LastName,
                FirstName = dto.FirstName
            };

            RegistryService.AddEmployee(employee);
            return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, employee);
        }


        [Authorize(Roles = "standard, admin")]
        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, UpdateEmployeeDTO dto)
        {
            

            var existingEmployee = RegistryService.GetEmployee(id);
            if (existingEmployee is null)
            {
                return NotFound();
            }

            RegistryService.UpdateEmployee(id, dto.Email, dto.DepartmentId);

            return NoContent();
        }

        [Authorize(Roles = "standard, admin")]
        [HttpPatch("{id}")]
        public IActionResult PatchEmployee(int id, PatchEmployeeDTO dto)
        {
            var existingEmployee = RegistryService.GetEmployee(id);
            if (existingEmployee is null)
            {
                return NotFound();
            }

            if (dto.Email != null)
                existingEmployee.Email = dto.Email;

            if (dto.DepartmentId.HasValue)
                existingEmployee.DepartmentId = dto.DepartmentId.Value;

            return NoContent();
        }

        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var employee = RegistryService.GetEmployee(id);

            if (employee is null)

                return NotFound();

            RegistryService.DeleteEmployee(id);

            return NoContent();
        }



    }
}
