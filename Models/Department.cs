using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace WebAPITask.Models
{
    public class Department
    {
        public int Id { get; set; }
        public required string Name { get; set; }
    }
}
