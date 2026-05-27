using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Web.Infrastructures.Entities;

namespace EmployeeManagement.Web.Infrastructures;

/// <summary>
/// DB接続用クラス
/// </summary>
public class EmployeeManagementDbContext : DbContext
{
    public EmployeeManagementDbContext(DbContextOptions<EmployeeManagementDbContext> options)
        : base(options)
    {
    }

    public DbSet<DeptEntity> Departments { get; set; }

    public DbSet<EmployeeEntity> Employees { get; set; }

    public DbSet<LoginEntity> Login { get; set; }
}