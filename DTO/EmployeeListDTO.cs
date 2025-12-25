namespace WebAPITask.DTO
{
    public class EmployeeListDTO
    {
        public int Id { get; set; }
   
        public required string Email { get; set; }

        public required string LastName { get; set; }
        public required string FirstName { get; set; }
    }
}
