namespace WebAPITask.DTO
{
    public class CreateEmployeeDTO
    {
        public int DepartmentId { get; set; }
        public required string Email { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
    }

}
