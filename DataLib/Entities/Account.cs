using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLib.Entities
{
public class Account
    {
        [Key]
        [Required]
        [RegularExpression(@"^ACC\d{4}$", ErrorMessage = "Account ID must start with 'ACC' followed by 4 digits (e.g., ACC1234)")]
        public string AccountId { get; set; }

        [Required]
        public string CustomerId { get; set; }

        [Required]
        [RegularExpression(@"^(Savings|Loan|FD)$", ErrorMessage = "AccountType must be Savings, Loan, or FD")]
        public string AccountType { get; set; }

        [Required]
        public string Status { get; set; } = "OPEN";
    }
}

