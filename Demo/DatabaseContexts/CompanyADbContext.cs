using Demo.ModelConfigurations;
using Demo.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DatabaseContexts
{
    internal class CompanyADbContext : DbContext
    {

        public CompanyADbContext() : base()
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = .; Database = CompanyAlEF;Trusted_Connection = true; TrustServerCertificate = true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            /// modelBuilder.ApplyConfiguration<Employee>(new EmployeeConfiguration());
            /// modelBuilder.ApplyConfiguration<Department>(new DepartmentConfiguration());

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Automatic Apply All Configurations Present In This Assembly From Separate Classes
            // Configurations Classes [ Classes Implementing IEntityTypeConfiguration<T> Interface ]

            modelBuilder.Entity<Employee>()
                        .HasOne(E => E.ManagedDepartment)
                        .WithOne(D => D.Manager)
                        .HasForeignKey<Department>(D => D.DeptManagerId)
                        .OnDelete(DeleteBehavior.Restrict);

            ///modelBuilder.Entity<Department>()
            ///            .HasOne(D => D.Manager)
            ///            .WithOne(E => E.ManagedDepartment)
            ///            .HasForeignKey<Department>(D => D.DeptManagerId)
            ///            .OnDelete(DeleteBehavior.Restrict);
            ///
            /// modelBuilder.Entity<Employee>()
            ///            .HasOne<Department>(e => e.ManagedDepartment)
            ///            .WithOne() // No Navigation Property In Department To Employee
            ///            .HasForeignKey<Department>(d => d.DeptManagerId);

            /// modelBuilder.Entity<Address>().ToTable("Employess").HasKey(A => A.EmpId);
            /// 
            /// modelBuilder.Entity<Employee>()
            ///             .HasOne(e => e.EmpAddress)
            ///             .WithOne(A => A.Employee)
            ///             .HasPrincipalKey<Employee>(e => e.EmpId);


            // Owned Entity Type Configuration
            modelBuilder.Entity<Employee>()
                        .OwnsOne(navigationExpression: E => E.EmpAddress, buildAction: OA =>
                        {
                            OA.Property(propertyExpression: A => A.City)
                            .HasColumnName(name: "EmployeeCity")
                            .HasColumnType(typeName: "varchar(20)")
                            .IsRequired();
                        });

            modelBuilder.Entity<Department>()
                        .OwnsOne(navigationExpression: D => D.Address, buildAction: OA =>
                        {
                            OA.Property(propertyExpression: A => A.City)
                              .HasColumnName(name: "DepartmentCity")
                              .HasColumnType(typeName: "varchar(50)");
                        });

            modelBuilder.Entity<Employee>()
                        .HasOne(E => E.EmployeeDepartment)
                        .WithMany(D => D.Employees)
                        .HasForeignKey(E => E.DepartmentId)
                        .IsRequired() // Make Relation Required [FK Not Allow NULL]
                        .OnDelete(DeleteBehavior.Restrict);

            // modelBuilder.Entity<Department>()
            //             .HasMany(D => D.Employees)
            //             .WithOne(E => E.EmployeeDepartment)
            //             .HasForeignKey(E => E.DepartmentId)
            //             .IsRequired() // Make Relation Required [FK Not Allow NULL]
            //             .OnDelete(DeleteBehavior.Restrict);

            /// modelBuilder.Entity<Student>()
            ///             .HasMany(S => S.Courses)
            ///             .WithMany(C => C.Students)
            ///             .UsingEntity(RT =>
            ///             {
            ///                 RT.ToTable("StudentCourses");
            ///                 RT.Property<int>("Grade"); // Shadow Property
            ///             }
            ///             );
            ///             

            modelBuilder.Entity<StudentCourse>()
                        .HasKey(SC => new { SC.StdId, SC.CrsId });

        }
        public DbSet<Employee> Employees { get; set; }

        /// public DbSet<Department> Departments { get; set; }
        /// public DbSet<Product> Products { get; set; }
        /// 

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }

    }
}
