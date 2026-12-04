using Microsoft.EntityFrameworkCore.Migrations;

namespace CompanyManagementAPI.Migrations;
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(name: "Departments", columns: table => new
        {
            Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
            Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
            Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => table.PrimaryKey("PK_Departments", x => x.Id));
        migrationBuilder.CreateTable(name: "Employees", columns: table => new
        {
            Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
            FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
            Email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
            Salary = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
            HireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            DepartmentId = table.Column<int>(type: "int", nullable: false)
        }, constraints: table =>
        {
            table.PrimaryKey("PK_Employees", x => x.Id);
            table.CheckConstraint("CK_Employees_Salary", "[Salary] > 0");
            table.ForeignKey("FK_Employees_Departments_DepartmentId", x => x.DepartmentId, "Departments", "Id", onDelete: ReferentialAction.Restrict);
        });
        migrationBuilder.CreateIndex("IX_Employees_DepartmentId", "Employees", "DepartmentId");
        migrationBuilder.CreateIndex("IX_Employees_Email", "Employees", "Email", unique: true);
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("Employees");
        migrationBuilder.DropTable("Departments");
    }
}
