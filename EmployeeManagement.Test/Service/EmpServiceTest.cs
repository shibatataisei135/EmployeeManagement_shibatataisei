using EmployeeManagement.Web.Infrastructures;
using EmployeeManagement.Web.Infrastructures.Repositories;
using EmployeeManagement.Web.Models;
using EmployeeManagement.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Test.Service;

/// <summary>
/// EmpService のテストクラス
/// </summary>
[TestClass]
public class EmpServiceTest
{
    /// <summary>
    /// テスト用の EmpService を作成する
    /// </summary>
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

    /// <summary>
    /// 共通の正常入力データを作成する
    /// </summary>
    private EmployeeFormModel CreateValidForm()
    {
        return new EmployeeFormModel
        {
            EmployeeNumber = "TEST001",
            EmployeeName = "テスト太郎",
            Email = "test@example.com",
            HireDate = "2026-05-28",
            DepartmentId = 1,
            Status = "在籍",
            Mode = "Create"
        };
    }

    [TestMethod]
    public void ValidateForConfirm_ShouldReturnError_WhenEmployeeNumberIsEmpty()
    {
        // Arrange
        var service = CreateService();
        var form = CreateValidForm();
        form.EmployeeNumber = "";

        // Act
        var result = service.ValidateForConfirm(form);

        // Assert
        Assert.AreEqual("社員番号を入力してください。", result);
    }

    [TestMethod]
    public void ValidateForConfirm_ShouldReturnError_WhenEmployeeNumberIsTooLong()
    {
        // Arrange
        var service = CreateService();
        var form = CreateValidForm();
        form.EmployeeNumber = "TEST12345678901234567890";

        // Act
        var result = service.ValidateForConfirm(form);

        // Assert
        Assert.AreEqual("社員番号は20文字以内で入力してください。", result);
    }

    [TestMethod]
    public void ValidateForConfirm_ShouldReturnError_WhenEmployeeNameIsEmpty()
    {
        // Arrange
        var service = CreateService();
        var form = CreateValidForm();
        form.EmployeeName = "";

        // Act
        var result = service.ValidateForConfirm(form);

        // Assert
        Assert.AreEqual("氏名を入力してください。", result);
    }

    [TestMethod]
    public void ValidateForConfirm_ShouldReturnError_WhenEmployeeNameIsTooLong()
    {
        // Arrange
        var service = CreateService();
        var form = CreateValidForm();
        form.EmployeeName = "あいうえおあいうえおあいうえおあいうえおあいうえおあいうえおあいうえおあいうえおあいうえおあいうえおあ";

        // Act
        var result = service.ValidateForConfirm(form);

        // Assert
        Assert.AreEqual("氏名は50文字以内で入力してください。", result);
    }

    [TestMethod]
    public void ValidateForConfirm_ShouldReturnError_WhenEmailIsTooLong()
    {
        // Arrange
        var service = CreateService();
        var form = CreateValidForm();
        form.Email = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa@example.com";

        // Act
        var result = service.ValidateForConfirm(form);

        // Assert
        Assert.AreEqual("メールアドレスは100文字以内で入力してください。", result);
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