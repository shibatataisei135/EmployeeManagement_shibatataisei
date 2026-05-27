namespace EmployeeManagement.Web.Models;

/// <summary>
/// 部門登録・更新画面と確認画面で使うFormModel
/// </summary>
public class DeptFormModel
{
    /// <summary>
    /// 部門ID
    /// </summary>
    public int? Id { get; set; }

    /// <summary>
    /// 部門名
    /// </summary>
    public string? DeptName { get; set; }

    /// <summary>
    /// 処理区分 Create:登録 Edit:更新
    /// </summary>
    public string? Mode { get; set; }
}