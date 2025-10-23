using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLib.Entities
{
  public class LoanTransaction
    {
        [Key]
        public int LoanTransactionId { get; set; }

        [Required]
        public string LoanAccountId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime TransactionDate { get; set; }

        [Required]
        [Range(1000, double.MaxValue, ErrorMessage = "Transaction amount must be positive and at least ₹1000")]
        public decimal Amount { get; set; }

        [Required]
        [RegularExpression(@"^(EMI Payment|Disbursement)$", ErrorMessage = "Transaction Type must be EMI Payment or Disbursement")]
        public string TransactionType { get; set; }

        [Required]
        public string CustomerId { get; set; }
        
    }
}
