using System.ComponentModel.DataAnnotations;

namespace PayrollSystem.Models
{
    public class Employee
    {
        public int EmployeeID { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [Display(Name = "First Name")]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [Display(Name = "Last Name")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        public string? Email { get; set; }

        public string? Phone { get; set; }

        [Required(ErrorMessage = "Hire date is required")]
        [Display(Name = "Hire Date")]
        public DateTime HireDate { get; set; }

        [Required(ErrorMessage = "Department is required")]
        [Display(Name = "Department")]
        public int DepartmentID { get; set; }

        public string? DepartmentName { get; set; }

        [Required(ErrorMessage = "Salary is required")]
        [Display(Name = "Basic Salary")]
        public decimal BasicSalary { get; set; }

        public bool IsActive { get; set; }

        // Computed property
        public string FullName => $"{FirstName} {LastName}";
    }
}