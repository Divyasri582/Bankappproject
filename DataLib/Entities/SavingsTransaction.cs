using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLib.Entities
{
 public class SavingsTransaction
    {
        [Key]
        public int TransactionId { get; set; }

        [Required]
        public string AccountId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime TransactionDate { get; set; }

        [Required]
        [Range(100, double.MaxValue, ErrorMessage = "Minimum transaction amount should be ₹100")]
        public decimal Amount { get; set; }

        [Required]
        [RegularExpression(@"^(Deposit|Withdraw)$", ErrorMessage = "Transaction Type must be Deposit or Withdraw")]
        public string TransactionType { get; set; }

        [Required]
        public string CustomerId { get; set; }
    }
}
