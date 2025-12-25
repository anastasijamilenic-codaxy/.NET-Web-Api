using WebAPITask.Models;

namespace WebAPITask.Data
{
    public static class RegistryService
    {
        private static List<Department> Departments { get;  } 
        private static List<Employee> Employees { get;}

        static int nextDepartmentId = 3;
        static int nextEmployeeId = 4;

        static RegistryService()
        {
            Departments = new List<Department>
            {
                new Department { Id = 1, Name = "First Department"},
                new Department{ Id = 2, Name = "Second Department"}
            };

            Employees = new List<Employee>
            {
                new Employee
                { Id = 1,
                  DepartmentId = 1,
                  Email = "ana@company.com",
                  FirstName = "Ana",
                  LastName = "Ivić"
                },

                new Employee
                { Id = 2,
                  DepartmentId = 1,
                  Email = "marko@company.com",
                  FirstName = "Marko",
                  LastName = "Marković"
                },

                new Employee
                { Id = 3,
                  DepartmentId = 2,
                  Email = "nina@company.com",
                  FirstName = "Ninna",
                  LastName = "Jović"
                }

            };
        }

        public static List<Department> GetAllDepartments() => Departments;
        public static List<Employee> GetAllEmployees() => Employees;

        public static Department? GetDepartment(int id) => Departments.FirstOrDefault(d => d.Id == id);

        public static Employee? GetEmployee(int id) => Employees.FirstOrDefault(e => e.Id == id);

        public static void AddDepartment(Department department)
        {
            department.Id = nextDepartmentId++;
            Departments.Add(department);
        }

        public static void AddEmployee(Employee employee)
        {
            employee.Id = nextEmployeeId++;
            Employees.Add(employee);
        }

        public static void DeleteDepartment(int id)
        {
            var department = GetDepartment(id);
            if (department is null)
                
                return;

            Departments.Remove(department);
    
        }

        public static void DeleteEmployee(int id)
        {
            var employee = GetEmployee(id);
            if (employee is null)

                return;

            Employees.Remove(employee);

        }

        public static void UpdateDepartment(Department department)
        {
            var index = Departments.FindIndex(d => d.Id == department.Id);
            if (index == -1)
                return;

            Departments[index] = department;
        }

        public static void UpdateEmployee(int id, string email, int departmentId)
        {
            var employee = GetEmployee(id);
            if (employee is null)
                return;

            employee.Email = email;
            employee.DepartmentId = departmentId;
        }

        public static List<Employee> GetEmployeesByDepartment(int departmentId)
        {
            return Employees.
                Where(e => e.DepartmentId == departmentId).ToList();
        }
    }
}
