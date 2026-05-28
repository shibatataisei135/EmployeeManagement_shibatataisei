using EmployeeManagement.Web.Infrastructures;
using EmployeeManagement.Web.Infrastructures.Entities;

namespace EmployeeManagement.Web.Infrastructures.Repositories;

/// <summary>
/// 社員テーブル employees にアクセスするRepository
/// </summary>
public class EmpRepository
{
    private readonly EmployeeManagementDbContext _context;

    public EmpRepository(EmployeeManagementDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// 全社員を取得する
    /// </summary>
    public List<EmployeeEntity> FindAllEmployees()
    {
        return _context.Employees.ToList();
    }

    /// <summary>
    /// 社員IDで社員を1件取得する
    /// </summary>
    public EmployeeEntity? FindEmployeeById(int? id)
    {
        return _context.Employees
            .FirstOrDefault(e => e.Id == id);
    }

    /// <summary>
    /// 社員番号が既に存在するか確認する
    /// </summary>
    public bool ExistsEmployeeNumber(string? employeeNumber)
    {
        return _context.Employees
            .Any(e => e.EmployeeNumber == employeeNumber);
    }

    /// <summary>
    /// 社員名が既に存在するか確認する
    /// </summary>
    public bool ExistsEmployeeName(string? employeeName)
    {
        return _context.Employees
            .Any(e => e.EmployeeName == employeeName);
    }

    /// <summary>
    /// 自分以外で同じ社員番号が存在するか確認する
    /// </summary>
    public bool ExistsEmployeeNumberExceptId(string? employeeNumber, int? id)
    {
        return _context.Employees
            .Any(e => e.EmployeeNumber == employeeNumber && e.Id != id);
    }

    /// <summary>
    /// 自分以外で同じ社員名が存在するか確認する
    /// </summary>
    public bool ExistsEmployeeNameExceptId(string? employeeName, int? id)
    {
        return _context.Employees
            .Any(e => e.EmployeeName == employeeName && e.Id != id);
    }

    /// <summary>
    /// 社員情報を登録する
    /// </summary>
    public void RegisterEmployee(EmployeeEntity employee)
    {
        _context.Employees.Add(employee);
        _context.SaveChanges();
    }

    /// <summary>
    /// 社員情報を更新する
    /// </summary>
    public void UpdateEmployee(EmployeeEntity employee)
    {
        var target = _context.Employees
            .FirstOrDefault(e => e.Id == employee.Id);

        if (target == null)
        {
            return;
        }

        target.EmployeeNumber = employee.EmployeeNumber;
        target.EmployeeName = employee.EmployeeName;
        target.Email = employee.Email;
        target.HireDate = employee.HireDate;
        target.DepartmentId = employee.DepartmentId;
        target.Status = employee.Status;

        _context.SaveChanges();
    }
    /// <summary>
/// メールアドレスが既に存在するか確認する
/// </summary>
public bool ExistsEmail(string? email)
{
    return _context.Employees
        .Any(e => e.Email == email);
}
}