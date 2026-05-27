using EmployeeManagement.Web.Infrastructures;
using EmployeeManagement.Web.Infrastructures.Entities;

namespace EmployeeManagement.Web.Infrastructures.Repositories;

/// <summary>
/// ログインテーブル login にアクセスするRepository
/// </summary>
public class LoginRepository
{
    private readonly EmployeeManagementDbContext _context;

    public LoginRepository(EmployeeManagementDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// ログインIDからログイン情報を取得する
    /// </summary>
    public LoginEntity? FindById(int? id)
    {
        return _context.Login
            .FirstOrDefault(l => l.Id == id);
    }
}