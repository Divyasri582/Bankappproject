using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLib.Entities
{
  public class Loan
    {
        [Key]
        [Required]
        [RegularExpression(@"^LN\d{4}$", ErrorMessage = "Loan Account ID must start with 'LN' followed by 4 digits (e.g., LN1001)")]
        public string LoanAccountId { get; set; }

        [Required]
        public string CustomerId { get; set; }

        [Required]
        [Range(10000, double.MaxValue, ErrorMessage = "Minimum Loan Amount should be ₹10,000")]
        public decimal LoanAmount { get; set; }

        [Required]
        [Range(0, 100, ErrorMessage = "Interest rate must be between 0 and 100")]
        public decimal InterestRate { get; set; }
    
        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
        [Required]
        [RegularExpression(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$", ErrorMessage = "Invalid PAN Number format")]
        public string PAN_Number { get; set; }

    }
}
