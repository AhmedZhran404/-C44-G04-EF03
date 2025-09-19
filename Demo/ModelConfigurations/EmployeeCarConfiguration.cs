using Demo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.ModelConfigurations
{
    internal class EmployeeCarConfiguration : IEntityTypeConfiguration<EmployeeCar>
    {
        public void Configure(EntityTypeBuilder<EmployeeCar> builder)
        {

            builder.HasOne(EC => EC.Employee)
                   .WithOne()
                   .HasForeignKey<EmployeeCar>( EC => EC.EmployeeId);

            builder.HasOne(EC => EC.Car)
                   .WithOne()
                   .HasForeignKey<EmployeeCar>(foreignKeyExpression: EC => EC.CarId);

            builder.HasKey(keyExpression: EC => EC.EmployeeId);

        }
    }
}
