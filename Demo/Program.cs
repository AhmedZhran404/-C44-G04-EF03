using Demo.DatabaseContexts;
using Demo.Models;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {




            /// using CompanyADbContext dbContext = new CompanyADbContext();
            /// 
            /// var Emp01 = dbContext.Employees.FirstOrDefault(predicate: E => E.EmpId == 80);
            /// 
            /// if (Emp01 is not null)
            /// {
            ///     Console.WriteLine(Emp01.EmpName); // Mohamed
            ///     Console.WriteLine(Emp01.EmpAddress?.Country); // null
            /// }
            /// 
            /// 
            /// var Emp01Address = dbContext.Set<Address>().FirstOrDefault(predicate: A => A.EmpId == 80);
            /// if (Emp01Address is not null)
            ///     Console.WriteLine(Emp01Address.Country); // Egypt
            /// 


            #region Many To Many Relationship

            using CompanyADbContext dbContext = new CompanyADbContext();
            
            /// dbContext.Students.Add(new Student() { SName = "Elbarbary" });
            /// 
            /// dbContext.Courses.AddRange(
            ///     new Course() { CName = "OOP" },
            ///     new Course() { CName = "C#" },
            ///     new Course() { CName = "EF Core" }
            ///     );


            var student01 = dbContext.Students.FirstOrDefault(S => S.StudentId == 1);
            
            var course01 = dbContext.Courses.FirstOrDefault(C => C.CourseId == 1);
            var course02 = dbContext.Courses.FirstOrDefault(C => C.CourseId == 2);
            
             
            /// if (student01 is not null && course01 is not null && course02 is not null)
            /// {
            ///     student01.Courses.Add(course01);
            ///     student01.Courses.Add(course02);
            ///     dbContext.SaveChanges();
            /// }

            /// if (course01 is not null  && student01 is not null)
            /// {
            ///     student01.StdCourses.Add(new StudentCourse()
            /// 	{
            /// 		Student = student01,
            /// 		Course = course01,
            /// 		Grade = 100
            /// 	});
            /// }
            /// 
            /// if (course02 is not null && student01 is not null)
            /// {
            ///     student01.StdCourses.Add(new StudentCourse()
            /// 	{
            /// 		Student = student01,
            /// 		Course = course02,
            /// 		Grade = 60
            /// 	});
            /// }
            /// 
            /// dbContext.SaveChanges(); 

            #endregion

            #region Data Seeding 

            #region Manual Data Seeding 

            //CompanyDbContext dbContext = new CompanyDbContext();
            //var Project01 = new Project() { PName = "P01" };
            //var Project02 = new Project() { PName = "P02" };
            //var Project03 = new Project() { PName = "P03" };

            //dbContext.Set<Project>().AddRange(Project01, Project02, Project03);
            //dbContext.SaveChanges();

            #endregion

            #region Dynamic Data Seeding 

            //using CompanyDbContext dbContext = new CompanyDbContext();

            //bool DataSeeded = CompanyDbContextSeed.DataSeeding(dbContext);
            //if (DataSeeded)
            //	Console.WriteLine("Data Seeded Successfully");
            //else
            //	Console.WriteLine("No Data Has Been Seeded");

            #endregion

            #endregion

            #region Loading Related Data 

            #region Example 01
            //var Emp01 = dbContext.Employees.FirstOrDefault(E => E.EmpId == 20);

            //if(Emp01 is not null)
            //{
            //	Console.WriteLine($"Employee Name = {Emp01.EmpName}"); // Sama
            //	Console.WriteLine($"Employee Department Id = {Emp01.DepartmentId}"); // 20
            //	Console.WriteLine($"Employee Department Name = {Emp01.EmployeeDepartment?.DeptName}"); // NULL

            //	var EmpDepartment = dbContext.Departments.FirstOrDefault(D => D.DeptId == Emp01.DepartmentId);
            //	Console.WriteLine($"Employee Department Name = {EmpDepartment?.DeptName}"); // HR

            //} 
            #endregion

            #region Example 02

            //var Emp01 = dbContext.Employees.Select(E=> new { E.EmpId , E.EmpName , E.DepartmentId , E.EmployeeDepartment.DeptName })
            //	.FirstOrDefault(E => E.EmpId == 20);
            //// EF Core automatically generates the necessary JOIN in SQL when you project a navigation property inside .Select()

            //if (Emp01 is not null)
            //{
            //	Console.WriteLine($"Employee Name = {Emp01.EmpName}"); // Sama
            //	Console.WriteLine($"Employee Department Id = {Emp01.DepartmentId}"); // 20
            //	Console.WriteLine($"Employee Department Name = {Emp01.DeptName}"); // HR
            //}

            #endregion

            #region Eager Loading 

            #region Example 01
            //var Emp01 = dbContext.Employees.Include(E => E.EmployeeDepartment)
            //	                           .FirstOrDefault(E => E.EmpId == 20);

            //if(Emp01 is not null)
            //{
            //	Console.WriteLine($"Employee Name = {Emp01.EmpName}"); // Sama
            //	Console.WriteLine($"Employee Department Id = {Emp01.DepartmentId}"); // 20
            //	Console.WriteLine($"Employee Department Name = {Emp01.EmployeeDepartment?.DeptName}"); // HR
            //	Console.WriteLine($"Employee Department Name = {Emp01.EmployeeDepartment?.DateOfCreation}"); // 10/30/2025 12:00:00 AM
            //} 
            #endregion

            #region Example 02

            //var EmployeeWithManagedDepartment = dbContext.Employees.Include(x => x.ManagedDepartment)
            //													   .FirstOrDefault(E => E.EmpId == 20);

            //if (EmployeeWithManagedDepartment is not null)
            //{
            //	Console.WriteLine($"Employee Name = {EmployeeWithManagedDepartment.EmpName}"); // Sama
            //	Console.WriteLine($"Employee Department Id = {EmployeeWithManagedDepartment.DepartmentId}"); // 20
            //	Console.WriteLine($"Employee Department Name = {EmployeeWithManagedDepartment.EmployeeDepartment?.DeptName}"); // NULL
            //	Console.WriteLine($"Employee Managed Department Id = {EmployeeWithManagedDepartment.ManagedDepartment?.DeptId}"); // 50
            //	Console.WriteLine($"Employee Managed Department Name = {EmployeeWithManagedDepartment.ManagedDepartment?.DeptName}"); // IT
            //}

            #endregion

            #region Example 03

            //var Student = dbContext.Students.Include(S => S.StdCourses)
            //	                            .ThenInclude(SC => SC.Course)
            //								.FirstOrDefault(S => S.StudentId == 1);


            //if(Student  is not null)
            //{
            //	Console.WriteLine($"Student Id : {Student.StudentId}"); //1 
            //	Console.WriteLine($"Student Name : {Student.SName}"); // Aliaa
            //	Console.WriteLine("Student Courses : ");
            //	foreach(var course in Student.StdCourses)
            //	{
            //		Console.WriteLine("Course Details :");
            //		Console.WriteLine($"Course Id: {course.CourseId}");
            //		Console.WriteLine($"Course Name : {course.Course?.CName}");
            //		Console.WriteLine($"Course Grade : {course.Grade}");
            //		Console.WriteLine("=====================");
            //	}	
            //}


            #endregion
            #endregion

            #region Explicit Loading 

            #region Example 01
            //var Employee = dbContext.Employees.FirstOrDefault(E => E.EmpId == 20);
            //if(Employee is not null)
            //{
            //	Console.WriteLine($"Employee Name :{Employee.EmpName}"); // Sama 
            //	Console.WriteLine($"Department Id : {Employee.DepartmentId}"); //20

            //	dbContext.Entry(Employee).Reference(E => E.EmployeeDepartment).Load();
            //	Console.WriteLine($"Department Name : {Employee.EmployeeDepartment?.DeptName}"); // HR
            //} 
            #endregion

            #region Example 02


            //var Department = dbContext.Departments.FirstOrDefault(E => E.DeptId == 20);
            //if(Department is not null)
            //{
            //	Console.WriteLine($"Department Id : {Department.DeptId}"); // 20
            //	Console.WriteLine($"Department Name : {Department.DeptName}"); // HR

            //	dbContext.Entry(Department).Collection(D => D.Employees)
            //		                             .Query().Where(E=>E.Age > 27).Load();
            //	foreach (var employee in Department.Employees)
            //	{
            //		Console.WriteLine($"{employee.EmpName}");
            //	}
            //}

            #endregion

            #endregion

            #region Lazy Loading 
            //var Emp01 = dbContext.Employees.FirstOrDefault(e => e.EmpId == 20);


            //if (Emp01 is not null)
            //{
            //	Console.WriteLine($"Employee Name = {Emp01.EmpName}"); // Sama
            //	Console.WriteLine($"Employee Department Id = {Emp01.DepartmentId}"); // 20
            //	Console.WriteLine($"Employee Department Name = {Emp01.EmployeeDepartment?.DeptName}"); // HR
            //}
            #endregion

            #endregion

            #region Join Operators

            #region Join() - Inner Join

            #region Example 01
            //var DepartmentsWithEmployees = dbContext.Departments
            //	                              .Join(dbContext.Employees  , 
            //								  D=>D.DeptId , 
            //								  E=>E.DepartmentId ,
            //								  (D , E) => new
            //								  {
            //									  EmployeeId = E.EmpId,
            //									  EmployeeName = E.EmpName,
            //									  DepartmentId = D.DeptId,
            //									  DepartmentName = D.DeptName
            //								  });

            //DepartmentsWithEmployees = from D in dbContext.Departments
            //						   join E in dbContext.Employees
            //						   on D.DeptId equals E.DepartmentId
            //						   select new
            //						   {
            //							   EmployeeId = E.EmpId,
            //							   EmployeeName = E.EmpName,
            //							   DepartmentId = D.DeptId,
            //							   DepartmentName = D.DeptName
            //						   };

            //foreach (var item in DepartmentsWithEmployees)
            //	Console.WriteLine(item); 
            #endregion

            #region Example 02
            //var DepartmentsWithManager = dbContext.Departments
            //								  .Join(dbContext.Employees,
            //								  D => D.DeptManagerId,
            //								  E => E.EmpId,
            //								  (D, E) => new
            //								  {
            //									  EmployeeId = E.EmpId,
            //									  EmployeeName = E.EmpName,
            //									  DepartmentId = D.DeptId,
            //									  DepartmentName = D.DeptName
            //								  });

            //DepartmentsWithManager = from D in dbContext.Departments
            //						   join E in dbContext.Employees
            //						   on D.DeptManagerId equals E.EmpId
            //						   select new
            //						   {
            //							   EmployeeId = E.EmpId,
            //							   EmployeeName = E.EmpName,
            //							   DepartmentId = D.DeptId,
            //							   DepartmentName = D.DeptName
            //						   };

            //foreach (var item in DepartmentsWithManager)
            //	Console.WriteLine(item);
            #endregion

            #endregion

            #endregion
        }
    }
}
