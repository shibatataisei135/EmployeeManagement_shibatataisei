using EmployeeManagement.Web.Infrastructures;
using EmployeeManagement.Web.Infrastructures.Repositories;
using EmployeeManagement.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Test.Service;

/// <summary>
/// LoginService のテストクラス
/// </summary>
[TestClass]
public class LoginServiceTest
{
    /// <summary>
    /// テスト用の LoginService を作成する
    /// </summary>
    private LoginService CreateService()
    {
        var options = new DbContextOptionsBuilder<EmployeeManagementDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=employee_management_db;Username=postgres;Password=training;")
            .Options;

        var context = new EmployeeManagementDbContext(options);

        // テスト用ログインテーブルとデータを準備する
        context.Database.ExecuteSqlRaw(@"
            CREATE TABLE IF NOT EXISTS login (
                id INT PRIMARY KEY,
                password VARCHAR(255) NOT NULL
            );
        ");

        context.Database.ExecuteSqlRaw(@"
            INSERT INTO login (id, password)
            VALUES (1, 'training')
            ON CONFLICT (id) DO UPDATE
            SET password = EXCLUDED.password;
        ");

        var loginRepository = new LoginRepository(context);

        return new LoginService(loginRepository);
    }

    [TestMethod]
    public void Authenticate_ShouldReturnFalse_WhenIdIsEmpty()
    {
        // Arrange
        var service = CreateService();

        // Act
        var result = service.Authenticate("", "training");

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void Authenticate_ShouldReturnFalse_WhenPasswordIsEmpty()
    {
        // Arrange
        var service = CreateService();

        // Act
        var result = service.Authenticate("1", "");

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void Authenticate_ShouldReturnFalse_WhenIdIsNotNumber()
    {
        // Arrange
        var service = CreateService();

        // Act
        var result = service.Authenticate("abc", "training");

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void Authenticate_ShouldReturnFalse_WhenLoginIdDoesNotExist()
    {
        // Arrange
        var service = CreateService();

        // Act
        var result = service.Authenticate("999999", "training");

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void Authenticate_ShouldReturnFalse_WhenPasswordIsWrong()
    {
        // Arrange
        var service = CreateService();

        // Act
        var result = service.Authenticate("1", "wrongpassword");

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void Authenticate_ShouldReturnTrue_WhenIdAndPasswordAreCorrect()
    {
        // Arrange
        var service = CreateService();

        // Act
        var result = service.Authenticate("1", "training");

        // Assert
        Assert.IsTrue(result);
    }
}