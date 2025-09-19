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
    internal class EmployeeProjectConfiguration : IEntityTypeConfiguration<EmployeeProject>
    {
        public void Configure(EntityTypeBuilder<EmployeeProject> builder)
        {
            builder.HasKey(ep => ep.EmpId);

            builder.HasOne(ep => ep.Employee)
                   .WithOne(e => e.EmployeeProject)
                   .HasForeignKey<EmployeeProject>(ep => ep.EmpId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ep => ep.Project)
                   .WithMany(p => p.ProjectEmployees)
                   .HasForeignKey(ep => ep.ProjId) // don't need to Specifify Where the Foreign Key Property If It Follows The Naming Convention
                                                   // because it come from Reference Collection Builder
                   .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
