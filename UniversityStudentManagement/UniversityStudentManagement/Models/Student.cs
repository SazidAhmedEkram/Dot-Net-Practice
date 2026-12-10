using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UniversityStudentManagement.Models;


public class AllowedDepartment : ValidationAttribute
{
    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
        if (value != null)
        {
            string department = value.ToString().ToLower();
            if (department != "cse" && department != "bba" && department != "eee")
            {
                return new ValidationResult(ErrorMessage ?? "Department must be in CSE or BBA or EEE");
                
            }
        }
        return ValidationResult.Success;
    }
}



[Table("students")]
public class Student
{
    public int? id { set; get; }
    
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100)]
    public string name { set; get; }
    
    [Required(ErrorMessage = "Department is required")]
    [StringLength(10)]
    [AllowedDepartment(ErrorMessage = "Department must be in CSE or BBA or EEE")]
    public string department { set; get; }
    
    [Required(ErrorMessage = "Program is required")]
    [StringLength(100)]
    public string program { set; get; }
    
    [Required(ErrorMessage = "Cpmpleted credits is required")]
    public int credit_completed { set; get; }
}