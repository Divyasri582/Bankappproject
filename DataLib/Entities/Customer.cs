using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLib.Entities
{
   public class Customer
    {
       [ Key]
        public string CustomerId { get; set; }

        [Required(ErrorMessage = "Customer Name is required")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Customer name should contain only alphabets")]
        [StringLength(50)]
        public string CustomerName { get; set; }

        [Required(ErrorMessage = "PAN Number is required")]
        [RegularExpression(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$", ErrorMessage = "Invalid PAN Number format (e.g., ABCDE1234F)")]
        public string PAN_Number { get; set; }

        [Required(ErrorMessage = "Date of Birth is required")]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(Customer), nameof(ValidateDOB))]
        public DateTime DOB { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(150)]
        public string Address { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Phone must be 10 digits")]
        public string Phone { get; set; }

        // Custom DOB validator
        public static ValidationResult ValidateDOB(DateTime dob, ValidationContext context)
        {
            if (dob > DateTime.Today)
                return new ValidationResult("Date of Birth cannot be a future date.");
            return ValidationResult.Success;
        }
    
    }
}
