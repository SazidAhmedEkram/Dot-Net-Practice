using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace EmployeeManagement.Models
{

    [Table("Employee")]
    public class Employee
    {
        [Key]
        public int EmpId { get; set; }

        [Required(ErrorMessage = "Please enter your name")]
        [StringLength(100)]
        public string EmpName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your phone number")]
        [StringLength(50)]
        public string Department { get; set; } = string.Empty;
        
        [Range(0, 1000000000)]
        public decimal Salary { get; set; }
        
        [Range(0, 60)]
        public int ExperienceYears { get; set; }
        
        [DataType( DataType.DateTime)]
        public DateTime JoinedAt { get; set; }
    }
}