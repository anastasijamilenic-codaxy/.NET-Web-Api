namespace WebAPITask.DTO
{
    public class EmployeeDetailsDTO
    {
        public int Id { get; set; }
        public int DepartmentId { get; set; }
        public required string Email { get; set; }

        public required string LastName { get; set; }
        public required string FirstName { get; set; }

        public required string DepartmentName { get; set; }
    }
}
