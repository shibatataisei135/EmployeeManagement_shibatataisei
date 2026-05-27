using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagement.Web.Infrastructures.Entities;

/// <summary>
/// ログインテーブル login を扱うEntity
/// </summary>
[Table("login")]
public class LoginEntity
{
    /// <summary>
    /// ログインID
    /// </summary>
    [Key]
    [Column("id")]
    public int? Id { get; set; }

    /// <summary>
    /// パスワード
    /// </summary>
    [Column("password")]
    public string? Password { get; set; }
}