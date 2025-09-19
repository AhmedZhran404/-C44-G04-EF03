using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo.Migrations
{
    /// <inheritdoc />
    public partial class EmployeeAndDepartmentAddressRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EmpAddress_Country",
                table: "Employess",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmpAddress_Street",
                table: "Employess",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeCity",
                table: "Employess",
                type: "varchar(20)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Address_Country",
                table: "Departments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Address_Street",
                table: "Departments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentCity",
                table: "Departments",
                type: "varchar(50)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmpAddress_Country",
                table: "Employess");

            migrationBuilder.DropColumn(
                name: "EmpAddress_Street",
                table: "Employess");

            migrationBuilder.DropColumn(
                name: "EmployeeCity",
                table: "Employess");

            migrationBuilder.DropColumn(
                name: "Address_Country",
                table: "Departments");

            migrationBuilder.DropColumn(
                name: "Address_Street",
                table: "Departments");

            migrationBuilder.DropColumn(
                name: "DepartmentCity",
                table: "Departments");
        }
    }
}
