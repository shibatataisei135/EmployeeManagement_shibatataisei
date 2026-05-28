namespace EmployeeManagement.Web.Models;

/// <summary>
/// 社員一覧に表示する1行分のModel
/// </summary>
public class EmpListItemModel
{
    public int? Id { get; set; }

    public string? EmployeeNumber { get; set; }

    public string? EmployeeName { get; set; }

    public string? DepartmentName { get; set; }
}