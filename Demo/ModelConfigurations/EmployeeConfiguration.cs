using Demo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Demo.ModelConfigurations
{
    internal class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("Employess");

            builder.HasKey(e => e.EmpId);


            builder//.Property("EMPID") // If EMPID Is Not Present In Class Will Throw Exception
                   //.Property<int>("EMPID") // Not In Model Class , Will Define Shadow Property [ Exist Only In Database ]
                   //.Property(typeof(Int32),"EMPID") // Not In Model Class , Will Define Shadow Property [ Exist Only In Database ]
                   .Property(e => e.EmpId)
                   .UseIdentityColumn(10, 10); // EF Core 5

            builder.Property(e => e.EmpName)
                   .HasColumnName("EmployeeName")
                   .HasColumnType("varchar")
                   .HasMaxLength(50);

            builder.Property(e => e.Salary)
                   .HasPrecision(10, 2);

            builder.ToTable(t => t.HasCheckConstraint("Check_Employee_Age_Range", "[Age] between 22 And 40"));

            /// //builder
            /// //.ToTable(t => t.HasCheckConstraint("Check_Employee_Age_DeniedValues", "[Age] not in (25,27,29,31)"));
            /// 
            /// //builder
            /// //.ToTable(t => t.HasCheckConstraint("Check_Employee_Age_DeniedValues", "[Age] in (25,27,29,31)"));
            /// 

            builder.Property(e => e.Email)
                   .IsRequired();

            builder.ToTable(t => t.HasCheckConstraint("Check_Employee_Email_Format", "[Email] like '_%@_%._%'"));

            builder.Property(e => e.PhoneNumber)
                   .IsRequired();
            builder.ToTable(t => t.HasCheckConstraint("Check_Employee_PhoneNumber_Format", "[PhoneNumber] like '+20%' and len([PhoneNumber]) = 13"));

            builder.Ignore(e => e.UserName);

        }
    }
}
