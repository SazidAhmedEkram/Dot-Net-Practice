using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Models;

public class DepartmentValidator : ValidationAttribute
{
    protected override ValidationResult IsValid(object? value, ValidationContext validationcontext)
    {
        if (value != null)
        {
            string department = value.ToString().ToLower();
            if (department != "cse" && department != "eee" && department != "bba")
            {
                return new ValidationResult(ErrorMessage ?? "Department must be CSE or EEE");
            }   
        }
        return ValidationResult.Success;
    }
}

[Table("Student")]
public class Student
{
    [Key]
    public int? StudentId { get; set; }
    
    [Required(ErrorMessage="Student name is required")]
    [StringLength(100, MinimumLength = 3)]
    public string StudentName { get; set; }
    
    [Required(ErrorMessage="Student email is required")]
    [EmailAddress]
    public string Email { get; set; }
    
    [Required(ErrorMessage="Department is required")]
    //[RegularExpression(@"^(BBA|CSE|EEE)$", ErrorMessage = "Department must be in BBA, CSE or EEE")]
    [DepartmentValidator(ErrorMessage = "Department must be in CSE or EEE or BBA")]
    public string Department { get; set; }
    
    [Required(ErrorMessage="CGPA is required")]
    [Range(0.00, 4.0)]
    public decimal CGPA { get; set; }
    
    [Required(ErrorMessage="Completed credits is required")]
    public int CreditCompleted { get; set; }

    [Required(ErrorMessage = "Admission date is required")]
    [DataType(DataType.DateTime)]
    public DateTime AdmissionDate { get; set; }
}