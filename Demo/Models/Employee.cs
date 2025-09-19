using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    // Model | [POCO Class] | Entity | Domain Entity

    internal class Employee
    {
        public int EmpId { get; set; }
        public string? EmpName { get; set; }
        public decimal Salary { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string? Password { get; set; }
        public string UserName => Email.Split('@')[0];

        // Navigation Property [One]
        // Ef Core => Employee May Be Manage One Department [ Optional ]
        public Department? ManagedDepartment { get; set; }

        public Address EmpAddress { get; set; } = null!;

        // Navigation Property [One]
        // Each Employee Must Be Work In One Department [ Madatory ]

        public Department EmployeeDepartment { get; set; } = null!;

        [ForeignKey(nameof(EmployeeDepartment))]
        public int DepartmentId { get; set; }

        [InverseProperty(nameof(EmployeeProject.Employee))]
        public EmployeeProject? EmployeeProject { get; set; }

    }


    // 1. Mapping By Convention

    /// internal class Employee
    /// {
    ///     public int Id { get; set; }
    ///     // Public Numeric Property Named As Id Or EmployeeId
    ///     // Automatically Assumed To Be Primary Key Of This Table With Identity Constraints
    ///     public string? EmpName { get; set; }
    ///     // Nullable Reference Type
    ///     // String? -> Mappped As NVarchar(max) Allow Null
    ///     public decimal Salary { get; set; }
    ///     // Value Type
    ///     // Salary Mapped As decimal(18,2) Not Allow Null
    ///     public int Age { get; set; }
    ///     // Value Type
    ///     // Age Mapped As int Not Allow Null
    /// 
    /// }

    // 2. Mapping By Data Annotation
    /// internal class Employee
    /// {
    ///     [Key]
    ///     public int EmpId { get; set; }
    ///     [Column(name: "EmployeeName", TypeName = "varchar")]
    ///     [MaxLength(length: 50, ErrorMessage = "Name Cannot Exceed 50 Chars")] // Message Application Validation
    ///     [MinLength(length: 3, ErrorMessage = "Name Must be At Least 3 Char")] // Application Validations
    ///     //[StringLength(50, MinimumLength = 3 ,ErrorMessage = "Name Cannot Exceed 50 Chars")] // Min , Message
    ///     //[Length(3, 50)] // Application Validation
    ///     // Application Validation Will No Mapped To database
    ///     public string? EmpName { get; set; }
    ///     [Column(TypeName = "decimal(10,2)")]
    ///     //[Precision(10, 2)]
    ///     public decimal Salary { get; set; }
    ///     //[Range(22,40)] // Application Validation
    ///     //[AllowedValues(24, 26,28, 30)] // Application Validation
    ///     [DeniedValues( 25, 27, 29, 31)] // Application Validation
    ///     public int Age { get; set; }
    ///     [Required]
    ///     [EmailAddress] // Application Validation
    ///     [DataType(DataType.EmailAddress)] // UI Hint To Display Value As Email Address [Front-End]
    ///     public string Email { get; set; }
    ///     [DataType(DataType.Password)]// UI Hint To Display Value As  Password [Front-End]
    ///     public string? Password { get; set; }
    ///     [Required]
    ///     [Phone] // Application Validation
    ///     [DataType(DataType.PhoneNumber)] // UI Hint To Display Value As  Phone Number[Front - End]
    ///     public string PhoneNumber { get; set; }
    ///     [NotMapped]
    ///     public string UserName => Email.Split('@')[0];
    /// }

}
