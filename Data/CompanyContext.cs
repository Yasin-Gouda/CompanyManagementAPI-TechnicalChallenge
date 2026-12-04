using CompanyManagementAPI.Models;
using Microsoft.EntityFrameworkCore;
namespace CompanyManagementAPI.Data;

public class CompanyContext(DbContextOptions<CompanyContext> options) : DbContext(options)
{
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Department>(entity =>
        {
            entity.ToTable("Departments");
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Name).IsRequired().HasMaxLength(100);
            entity.Property(d => d.Description).IsRequired().HasMaxLength(500);
            entity.Property(d => d.Location).IsRequired().HasMaxLength(200);
        });
        builder.Entity<Employee>(entity =>
        {
            entity.ToTable("Employees", table => table.HasCheckConstraint("CK_Employees_Salary", "[Salary] > 0"));
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(254);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Salary).HasPrecision(18, 2);
            entity.HasOne(e => e.Department).WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
