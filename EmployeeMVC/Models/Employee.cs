using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeMVC.Models
{
    public class Employee
    {
        [Key]
        [Required]
        public int ID { get; set; }  // Must be unique

        [Required(ErrorMessage = "Name is required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Only letters and spaces allowed")]
        [MinLength(15, ErrorMessage = "Minimum 15 characters required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Date of Birth is required")]
        [CustomValidation(typeof(Employee), nameof(ValidateYearOfBirth))]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Date of Joining is required")]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(Employee), nameof(ValidateDOJ))]
        public DateTime DateOfJoining { get; set; }

        [Range(12000, 60000, ErrorMessage = "Salary must be between 12000 and 60000")]
        public decimal? Salary { get; set; }

        [Required(ErrorMessage = "Department is required")]
        [RegularExpression(@"^(HR|Accts|IT)$", ErrorMessage = "Dept must be HR, Accts, or IT")]
        public string Dept { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Retype Password is required")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords must match")]
        [NotMapped]
        public string RetypePassword { get; set; }

        // Custom validations
        public static ValidationResult ValidateYearOfBirth(DateTime dob, ValidationContext context)
        {
            if (dob.Year < 2002 || dob.Year > 2005)
                return new ValidationResult("Year of Birth must be between 2002 and 2005");
            return ValidationResult.Success;
        }

        public static ValidationResult ValidateDOJ(DateTime doj, ValidationContext context)
        {
            if (doj > DateTime.Now)
                return new ValidationResult("Date of Joining cannot be in the future");
            return ValidationResult.Success;
        }
    }
}
