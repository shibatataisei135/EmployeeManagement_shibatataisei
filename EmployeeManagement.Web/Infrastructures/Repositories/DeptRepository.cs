using EmployeeManagement.Web.Infrastructures;
using EmployeeManagement.Web.Infrastructures.Entities;

namespace EmployeeManagement.Web.Infrastructures.Repositories;

/// <summary>
/// 部門テーブル departments にアクセスするRepository
/// </summary>
public class DeptRepository
{
    private readonly EmployeeManagementDbContext _context;

    public DeptRepository(EmployeeManagementDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// 全部門を取得する
    /// </summary>
    public List<DeptEntity> FindAllDepartments()
    {
        return _context.Departments.ToList();
    }

    /// <summary>
    /// 部門IDから部門情報を取得する
    /// </summary>
    public DeptEntity? FindDepartmentById(int? id)
    {
        return _context.Departments
            .FirstOrDefault(d => d.Id == id);
    }

    /// <summary>
    /// 部門名が既に存在するか確認する
    /// </summary>
    public bool ExistsDepartmentName(string? deptName)
    {
        return _context.Departments
            .Any(d => d.DeptName == deptName);
    }

    /// <summary>
    /// 自分以外で同じ部門名が存在するか確認する
    /// </summary>
    public bool ExistsDepartmentNameExceptId(string? deptName, int? id)
    {
        return _context.Departments
            .Any(d => d.DeptName == deptName && d.Id != id);
    }

    /// <summary>
    /// 部門情報を登録する
    /// </summary>
    public void RegisterDepartment(DeptEntity department)
    {
        _context.Departments.Add(department);
        _context.SaveChanges();
    }

    /// <summary>
    /// 部門情報を更新する
    /// </summary>
    public void UpdateDepartment(DeptEntity department)
    {
        var target = _context.Departments
            .FirstOrDefault(d => d.Id == department.Id);

        if (target == null)
        {
            return;
        }

        target.DeptName = department.DeptName;

        _context.SaveChanges();
    }
}