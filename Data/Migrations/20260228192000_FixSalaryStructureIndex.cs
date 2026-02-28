using Microsoft.EntityFrameworkCore.Migrations;

namespace AttendanceSystem.Data.Migrations;

public partial class FixSalaryStructureIndex : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_SalaryStructures_EmployeeId",
            table: "SalaryStructures");

        migrationBuilder.CreateIndex(
            name: "IX_SalaryStructures_EmployeeId",
            table: "SalaryStructures",
            column: "EmployeeId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_SalaryStructures_EmployeeId",
            table: "SalaryStructures");

        migrationBuilder.CreateIndex(
            name: "IX_SalaryStructures_EmployeeId",
            table: "SalaryStructures",
            column: "EmployeeId",
            unique: true);
    }
}
