using EmployeeManagement.Web.Infrastructures;
using EmployeeManagement.Web.Infrastructures.Repositories;
using EmployeeManagement.Web.Models;
using EmployeeManagement.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Test.Service;

/// <summary>
/// DeptService のテストクラス
/// </summary>
[TestClass]
public class DeptServiceTest
{
    /// <summary>
    /// テスト用の DeptService を作成する
    /// </summary>
    private DeptService CreateService()
    {
        var options = new DbContextOptionsBuilder<EmployeeManagementDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=employee_management_db;Username=postgres;Password=training;")
            .Options;

        var context = new EmployeeManagementDbContext(options);

        var deptRepository = new DeptRepository(context);

        return new DeptService(deptRepository);
    }

    /// <summary>
    /// 共通の正常入力データを作成する
    /// </summary>
    private DeptFormModel CreateValidForm()
    {
        return new DeptFormModel
        {
            DeptName = "テスト部門",
            Mode = "Create"
        };
    }

    [TestMethod]
    public void ValidateForConfirm_ShouldReturnError_WhenDeptNameIsEmpty()
    {
        // Arrange
        var service = CreateService();
        var form = CreateValidForm();
        form.DeptName = "";

        // Act
        var result = service.ValidateForConfirm(form);

        // Assert
        Assert.AreEqual("部門名を入力してください。", result);
    }

    [TestMethod]
    public void ValidateForConfirm_ShouldReturnError_WhenDeptNameIsTooLong()
    {
        // Arrange
        var service = CreateService();
        var form = CreateValidForm();
        form.DeptName = "あいうえおあいうえおあいうえおあいうえおあいうえおあいうえおあいうえおあいうえおあいうえおあいうえおあ";

        // Act
        var result = service.ValidateForConfirm(form);

        // Assert
        Assert.AreEqual("部門名は50文字以内で入力してください。", result);
    }

    [TestMethod]
    public void ValidateForConfirm_ShouldReturnError_WhenDeptNameAlreadyExists()
    {
        // Arrange
        var service = CreateService();

        var form = new DeptFormModel
        {
            DeptName = "経営企画部",
            Mode = "Create"
        };

        // Act
        var result = service.ValidateForConfirm(form);

        // Assert
        Assert.AreEqual("入力された部門名は既に登録されています。", result);
    }

    [TestMethod]
    public void ValidateForConfirm_ShouldReturnNull_WhenDeptNameIsValid()
    {
        // Arrange
        var service = CreateService();

        var form = new DeptFormModel
        {
            DeptName = "テスト部門_" + Guid.NewGuid().ToString(),
            Mode = "Create"
        };

        // Act
        var result = service.ValidateForConfirm(form);

        // Assert
        Assert.IsNull(result);
    }
}