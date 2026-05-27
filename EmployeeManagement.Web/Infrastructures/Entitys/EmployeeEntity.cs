using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagement.Web.Infrastructures.Entities;

/// <summary>
/// 社員テーブル employees を扱うEntity
/// </summary>
[Table("employees")]
public class EmployeeEntity
{
    [Key]
    [Column("id")]
    public int? Id { get; set; }

    [Column("employee_no")]
    public string? EmployeeNumber { get; set; }

    [Column("name")]
    public string? EmployeeName { get; set; }

    [Column("email")]
    public string? Email { get; set; }

    [Column("hire_date")]
    public DateTime? HireDate { get; set; }

    [Column("dept_id")]
    public int? DepartmentId { get; set; }

    [Column("status")]
    public string? Status { get; set; }
}