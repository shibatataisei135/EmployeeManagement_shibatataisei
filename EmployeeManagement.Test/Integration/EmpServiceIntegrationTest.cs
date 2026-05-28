using EmployeeManagement.Web.Infrastructures;
using EmployeeManagement.Web.Infrastructures.Repositories;
using EmployeeManagement.Web.Models;
using EmployeeManagement.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Test.Integration;

/// <summary>
/// EmpService と Repository と DB の結合テスト
/// </summary>
[TestClass]
public class EmpServiceIntegrationTest
{
    private EmpService CreateService()
    {
        var options = new DbContextOptionsBuilder<EmployeeManagementDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=employee_management_db;Username=postgres;Password=training;")
            .Options;

        var context = new EmployeeManagementDbContext(options);

        var empRepository = new EmpRepository(context);
        var deptRepository = new DeptRepository(context);

        return new EmpService(empRepository, deptRepository);
    }

    private EmployeeFormModel CreateValidForm()
    {
        return new EmployeeFormModel
        {
            EmployeeNumber = "ITEST_" + Guid.NewGuid().ToString("N").Substring(0, 8),
            EmployeeName = "結合テスト太郎_" + Guid.NewGuid().ToString("N").Substring(0, 4),
            Email = "integration@example.com",
            HireDate = "2026-05-28",
            DepartmentId = 1,
            Status = "在籍",
            Mode = "Create"
        };
    }

    [TestMethod]
    public void ValidateForConfirm_ShouldSetDepartmentName_WhenDepartmentIdExists()
    {
        // Arrange
        var service = CreateService();
        var form = CreateValidForm();
        form.DepartmentId = 1;

        // Act
        var result = service.ValidateForConfirm(form);

        // Assert
        Assert.IsNull(result);
        Assert.IsNotNull(form.DepartmentName);
    }

    [TestMethod]
    public void ValidateForConfirm_ShouldReturnError_WhenDepartmentIdDoesNotExist()
    {
        // Arrange
        var service = CreateService();
        var form = CreateValidForm();
        form.DepartmentId = 999999;

        // Act
        var result = service.ValidateForConfirm(form);

        // Assert
        Assert.AreEqual("入力された部門IDは存在しません。", result);
    }
}