using System.ComponentModel.DataAnnotations;

namespace testproject.api.Models
{
    public class EmployeeDTO
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public DateTime JoiningDate { get; set; }
        public float Salary { get; set; }
    }
}
