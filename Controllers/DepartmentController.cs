using Microsoft.AspNetCore.Mvc;
using WebAPITask.Data;
using WebAPITask.DTO;
using WebAPITask.Models;
using Microsoft.AspNetCore.Authorization;

namespace WebAPITask.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/departments")]
    public class DepartmentController : ControllerBase
    {
        

        private readonly ILogger<DepartmentController> _logger;

        public DepartmentController(ILogger<DepartmentController> logger)
        {
            _logger = logger;
        }

        [Authorize(Roles = "viewer, standard, admin")]
        [HttpGet]
        public ActionResult<List<Department>> GetAllDepartments() => RegistryService.GetAllDepartments();

        [Authorize(Roles = "viewer, standard, admin")]
        [HttpGet("{id}")]
        public ActionResult<DepartmentDetailsDTO> GetDepartment(int id)
        {
            var department = RegistryService.GetDepartment(id);

            if (department == null)
                return NotFound();

            var employeeCount = RegistryService.
                GetAllEmployees().
                Count(e => e.DepartmentId == id);

            var dto = new DepartmentDetailsDTO
            {
                Id = department.Id,
                Name = department.Name,
                EmployeeCount = employeeCount
            };

            return Ok(dto);
           
        }
        [Authorize(Roles = "viewer, standard, admin")]
        [HttpGet("{id}/employees")]
        public ActionResult<List<EmployeeListDTO>> GetEmployeesForDepartment(int id)
        {
            var department = RegistryService.GetDepartment(id);

            if (department == null)
                return NotFound();

            var employees = RegistryService.GetEmployeesByDepartment(id);

            var dtos = new List<EmployeeListDTO>();

            foreach( var employee in employees)
            {
                dtos.Add(new EmployeeListDTO
                {
                    Id = employee.Id,
                    Email = employee.Email,
                    LastName = employee.LastName,
                    FirstName = employee.FirstName
                });
            }

            return Ok(dtos);    

        }

        [Authorize(Roles = "standard, admin")]
        [HttpPost]
        public IActionResult CreateDepartment(CreateDepartmentDTO dto)
        {
            var department = new Department
            {
                Name = dto.Name
            };

            RegistryService.AddDepartment(department);

            return CreatedAtAction(
                nameof(GetDepartment),
                new { id = department.Id },
                department
            );
        }

        [Authorize(Roles = "standard, admin")]
        [HttpPut("{id}")]
        public IActionResult UpdateDepartment(int id, CreateDepartmentDTO dto)
        {
         

            var existingDepartment = RegistryService.GetDepartment(id);
            if(existingDepartment is null)
            {
                return NotFound();
            }

            existingDepartment.Name = dto.Name;

            return NoContent();
        }

        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public IActionResult DeleteDepartment(int id)
        {
            var department = RegistryService.GetDepartment(id);

            if(department is null)
           
                return NotFound();

            RegistryService.DeleteDepartment(id);

            return NoContent();
        }
       
    }
}
