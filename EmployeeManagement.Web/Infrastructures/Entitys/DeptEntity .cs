using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagement.Web.Infrastructures.Entities;

/// <summary>
/// 部門テーブル departments を扱うEntity
/// </summary>
[Table("departments")]
public class DeptEntity
{
    [Key]
    [Column("id")]
    public int? Id { get; set; }

    [Column("dept_name")]
    public string? DeptName { get; set; }
}