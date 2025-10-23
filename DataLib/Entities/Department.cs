using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLib.Entities
{
public class Department
    {
        [Key]
     
        public string DepartmentId { get; set; } // e.g., DEPT01
        public string DepartmentName { get; set; }
    }
}
