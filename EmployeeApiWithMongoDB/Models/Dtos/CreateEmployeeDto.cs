using System.ComponentModel.DataAnnotations;

namespace EmployeeApiWithMongoDB.Models.Dtos
{
    public class CreateEmployeeDto
    {
        [Required]
        public string Name { get; set; } = null!;
       
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
        
        [Required]
        public string Department { get; set; } = null!;
        
        [Required]
        [Phone ]
        public string Phone { get; set; } = null!;
        
        [Required]
        [Range(10000, 1000000)]
        public int Salary { get; set; }

    }
}
