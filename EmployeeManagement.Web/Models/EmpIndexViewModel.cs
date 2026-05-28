using EmployeeManagement.Web.Infrastructures.Entities;

namespace EmployeeManagement.Web.Models;

/// <summary>
/// 社員一覧画面で使用するViewModel
/// </summary>
public class EmpIndexViewModel
{
    /// <summary>
    /// 社員一覧
    /// </summary>
    public List<EmpListItemModel> Employees { get; set; } = new();

    /// <summary>
    /// 選択された社員
    /// </summary>
    public EmployeeEntity? SelectedEmployee { get; set; }

    /// <summary>
    /// 選択された社員の部門名
    /// </summary>
    public string? SelectedDepartmentName { get; set; }
}