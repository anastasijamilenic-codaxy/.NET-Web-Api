namespace WebAPITask.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public int DepartmentId { get; set; }
        public required string Email { get; set; }

        public required string LastName { get; set; }
        public required string FirstName { get; set; }
    }
}
