namespace EmployeeManagement.Web.Models;

/// <summary>
/// 社員登録画面と確認画面で使うFormModel
/// </summary>
public class EmployeeFormModel
{
    public string? EmployeeNumber { get; set; }

    public string? EmployeeName { get; set; }

    public string? Email { get; set; }

    public string? HireDate { get; set; }

    public int? DepartmentId { get; set; }

    public string? DepartmentName { get; set; }

    public string? Status { get; set; }
    
    public int? Id { get; set; }

    public string? Mode { get; set; }
    /// <summary>

}