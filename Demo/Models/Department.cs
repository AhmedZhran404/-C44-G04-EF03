using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class Department
    {
        public int DeptId { get; set; }

        public string DeptName { get; set; }

        public DateTime DateOfCreation { get; set; }

        public int Serial { get; set; }

        /// Foreign Key Property By Convention
        /// By Convention : [ ManagerId , ManagerEmpId , EmployeeId , EmployeeEmpId ]
        ///public int ManagerId { get; set; }
        ///
        // By Data Annotation
        // [ForeignKey("Manager")]
        // [ForeignKey(nameof(Manager))]
        public int DeptManagerId { get; set; }

        // Navigation Property [ One To One ]
        // Ef Core => Depaertment Has One Employee To Manage It [ Madatory ]
        public Employee Manager { get; set; } = null!;

        public Address Address { get; set; } = null!;

        // Navigation Property [ Many ]
        // Department Contains Many Employees

        public ICollection<Employee> Employees { get; set; } = new HashSet<Employee>();

    }
}
