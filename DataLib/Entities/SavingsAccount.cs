using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLib.Entities
{
  public class SavingsAccount
    {
        [Key]
        [Required]
        public string AccountId { get; set; }

        [Required]
        [Range(1000, double.MaxValue, ErrorMessage = "Minimum balance should be ₹1000")]
        public decimal Balance { get; set; }

        [Required]
        public string CustomerId { get; set; }
        [Required]
        [RegularExpression(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$", ErrorMessage = "Invalid PAN Number format")]
        public string PAN_Number { get; set; }



    }
}
