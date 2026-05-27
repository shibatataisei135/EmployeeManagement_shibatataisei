using EmployeeManagement.Web.Infrastructures.Entities;
using EmployeeManagement.Web.Infrastructures.Repositories;
using EmployeeManagement.Web.Models;

namespace EmployeeManagement.Web.Services;

/// <summary>
/// 部門情報に関する処理を行うService
/// </summary>
public class DeptService
{
    private readonly DeptRepository _deptRepository;

    public DeptService(DeptRepository deptRepository)
    {
        _deptRepository = deptRepository;
    }

    /// <summary>
    /// 部門一覧を取得する
    /// </summary>
    public List<DeptEntity> GetDepartmentList()
    {
        return _deptRepository.FindAllDepartments();
    }

    /// <summary>
    /// 部門更新画面に表示するFormModelを取得する
    /// </summary>
    public DeptFormModel? GetEditForm(int id)
    {
        var department = _deptRepository.FindDepartmentById(id);

        if (department == null)
        {
            return null;
        }

        return new DeptFormModel
        {
            Id = department.Id,
            DeptName = department.DeptName,
            Mode = "Edit"
        };
    }

    /// <summary>
    /// 部門登録・更新確認画面に進めるか確認する
    /// </summary>
    public string? ValidateForConfirm(DeptFormModel form)
    {
        if (string.IsNullOrWhiteSpace(form.DeptName))
        {
            return "部門名を入力してください。";
        }

        if (form.DeptName.Length > 50)
        {
            return "部門名は50文字以内で入力してください。";
        }

        if (form.Mode == "Edit")
        {
            if (_deptRepository.ExistsDepartmentNameExceptId(form.DeptName, form.Id))
            {
                return "入力された部門名は既に登録されています。";
            }
        }
        else
        {
            if (_deptRepository.ExistsDepartmentName(form.DeptName))
            {
                return "入力された部門名は既に登録されています。";
            }
        }

        return null;
    }

    /// <summary>
    /// 部門情報を登録する
    /// </summary>
    public void RegisterDepartment(DeptFormModel form)
    {
        var department = new DeptEntity
        {
            DeptName = form.DeptName
        };

        _deptRepository.RegisterDepartment(department);
    }

    /// <summary>
    /// 部門情報を更新する
    /// </summary>
    public void UpdateDepartment(DeptFormModel form)
    {
        var department = new DeptEntity
        {
            Id = form.Id,
            DeptName = form.DeptName
        };

        _deptRepository.UpdateDepartment(department);
    }
}