using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLib.Entities
{
    public class FDTransaction
    {
        [Key]
        public int FDTransactionId { get; set; }

        [Required]
        public string FDAccountId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime TransactionDate { get; set; }

        [Required]
        [Range(1000, double.MaxValue, ErrorMessage = "Minimum transaction amount should be ₹1000")]
        public decimal Amount { get; set; }

        [Required]
        public string TransactionType { get; set; } // "Deposit" or "Withdrawal"

        [Required]
        public string CustomerId { get; set; }
    }
}
