using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLib.Entities
{
 public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [RegularExpression(@"^EMP\d{3}$", ErrorMessage = "Employee ID must start with EMP and 3 digits (e.g., EMP001)")]
        public string EmployeeId { get; set; }

        [Required]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Employee name must contain only alphabets")]
        public string EmployeeName { get; set; }

        [Required]
        public string DepartmentId { get; set; }

        [Required]
        [RegularExpression(@"^[EM]$", ErrorMessage = "Employee Type must be 'E' (Employee) or 'M' (Manager)")]
        public char EmployeeType { get; set; }

        [Required]
        [RegularExpression(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$", ErrorMessage = "Invalid PAN Number format")]
        public string PAN_Number { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        [Required]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Phone number must be 10 digits")]
        public string Phone { get; set; }
    }
}
