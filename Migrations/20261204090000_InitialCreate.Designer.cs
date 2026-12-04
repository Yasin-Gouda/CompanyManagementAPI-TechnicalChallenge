using CompanyManagementAPI.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace CompanyManagementAPI.Migrations;
[DbContext(typeof(CompanyContext))]
[Migration("20261204090000_InitialCreate")]
public partial class InitialCreate
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.0").HasAnnotation("Relational:MaxIdentifierLength", 128);
        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);
        modelBuilder.Entity("CompanyManagementAPI.Models.Department", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
            b.Property<string>("Description").IsRequired().HasMaxLength(500).HasColumnType("nvarchar(500)");
            b.Property<string>("Location").IsRequired().HasMaxLength(200).HasColumnType("nvarchar(200)");
            b.Property<string>("Name").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
            b.HasKey("Id");
            b.ToTable("Departments");
        });
        modelBuilder.Entity("CompanyManagementAPI.Models.Employee", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<int>("DepartmentId").HasColumnType("int");
            b.Property<string>("Email").IsRequired().HasMaxLength(254).HasColumnType("nvarchar(254)");
            b.Property<string>("FullName").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
            b.Property<DateTime>("HireDate").HasColumnType("datetime2");
            b.Property<decimal>("Salary").HasPrecision(18, 2).HasColumnType("decimal(18,2)");
            b.HasKey("Id");
            b.HasIndex("DepartmentId");
            b.HasIndex("Email").IsUnique();
            b.ToTable("Employees", t => t.HasCheckConstraint("CK_Employees_Salary", "[Salary] > 0"));
        });
        modelBuilder.Entity("CompanyManagementAPI.Models.Employee", b =>
        {
            b.HasOne("CompanyManagementAPI.Models.Department", "Department").WithMany("Employees")
                .HasForeignKey("DepartmentId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.Navigation("Department");
        });
        modelBuilder.Entity("CompanyManagementAPI.Models.Department", b => b.Navigation("Employees"));
    }
}
