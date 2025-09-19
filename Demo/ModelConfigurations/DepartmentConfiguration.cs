using Demo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Demo.ModelConfigurations
{
    internal class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> D)
        {

                D.ToTable("Departments");
                D.HasKey(keyExpression: D => D.DeptId);
                D.Property(propertyExpression: D => D.DeptId).UseIdentityColumn(seed: 10, increment: 10);

                D.Property(propertyExpression: D => D.DeptName)
                 .HasColumnName(name: "DepartmentName")
                 .HasColumnType(typeName: "varchar")
                 .HasMaxLength(maxLength: 50)
                 .IsRequired(required: false)
                 .HasDefaultValue(value: "HR");

                D.Property(propertyExpression: D => D.DateOfCreation)
                 .IsRequired(required: true)
                 .HasAnnotation(annotation: "DataType", value: "DateTime") // Ef Core Will Not Use This Annotat
                 .HasDefaultValueSql(sql: "GETDATE()"); // Get Current DateTime When Row | Record Inserted
                                                        //.HasComputedColumnSqL("GetDate()"); // Calculated By SQL Server Every Time You Query DateOfCreation
                                                        //.HasDefaultValue(DateTime. Now); // Use DateTime. Now -> Time Migration

                D.Ignore(D => D.Serial);

        }
    }
}
