using EmployeeManagement.Web.Infrastructures.Entities;

namespace EmployeeManagement.Web.Models;

/// <summary>
/// 社員一覧画面で使うViewModel
/// </summary>
public class EmpIndexViewModel
{
    /// <summary>
    /// 社員一覧
    /// </summary>
    public List<EmployeeEntity> Employees { get; set; } = new();

    /// <summary>
    /// 選択された社員情報
    /// </summary>
    public EmployeeEntity? SelectedEmployee { get; set; }
}