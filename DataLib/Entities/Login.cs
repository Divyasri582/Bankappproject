using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLib.Entities
{
   public class Login
    {
        [Key]
        public int LoginID { get; set; }

        [Required]
        public string UserID { get; set; } // CustomerId or EmployeeId

        [Required]
        [RegularExpression(@"^[CEM]$", ErrorMessage = "UserRole must be 'C', 'E', or 'M'")]
        public string UserRole { get; set; }

        [Required]
        [StringLength(20, MinimumLength = 4, ErrorMessage = "Password must be between 4 and 20 characters")]
        public string Password { get; set; }
    }
}
