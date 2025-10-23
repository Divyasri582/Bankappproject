using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLib.Entities
{
    public class FixedDeposit
    {
        [Key]
        [Required]
        [RegularExpression(@"^FD\d{4}$", ErrorMessage = "FD Account ID must start with 'FD' followed by 4 digits (e.g., FD1001)")]
        public string FDAccountId { get; set; }

        [Required]
        public string CustomerId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
        [Required]
        [RegularExpression(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$", ErrorMessage = "Invalid PAN Number format")]
        public string PAN_Number { get; set; }


        [Required]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(FixedDeposit), nameof(ValidateEndDate))]
        public DateTime EndDate { get; set; }

        [Required]
        [Range(10000, double.MaxValue, ErrorMessage = "Minimum FD amount should be ₹10,000")]
        public decimal Amount { get; set; }

        public decimal FD_ROI { get; set; } // Auto calculated

        [ForeignKey("CustomerId")]
        public virtual Customer Customer { get; set; }

        public static ValidationResult ValidateEndDate(DateTime endDate, ValidationContext context)
        {
            if (endDate <= DateTime.Today)
                return new ValidationResult("End Date must be a future date.");
            return ValidationResult.Success;
        }
    }
}
