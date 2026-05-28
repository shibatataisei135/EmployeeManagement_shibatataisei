using EmployeeManagement.Web.Infrastructures.Entities;
using EmployeeManagement.Web.Infrastructures.Repositories;
using EmployeeManagement.Web.Models;

namespace EmployeeManagement.Web.Services;

/// <summary>
/// 社員情報に関する処理を行うService
/// </summary>
public class EmpService
{
    private readonly EmpRepository _empRepository;
    private readonly DeptRepository _deptRepository;

    public EmpService(EmpRepository empRepository, DeptRepository deptRepository)
    {
        _empRepository = empRepository;
        _deptRepository = deptRepository;
    }

   /// <summary>
/// 社員一覧画面に表示する情報を取得する
/// </summary>
public EmpIndexViewModel GetIndexViewModel(int? selectedId)
{
    var viewModel = new EmpIndexViewModel();

    var employees = _empRepository.FindAllEmployees();

    foreach (var employee in employees)
    {
        var department = _deptRepository.FindDepartmentById(employee.DepartmentId);

        viewModel.Employees.Add(new EmpListItemModel
        {
            Id = employee.Id,
            EmployeeNumber = employee.EmployeeNumber,
            EmployeeName = employee.EmployeeName,
            DepartmentName = department?.DeptName
        });
    }

    if (selectedId != null)
    {
        viewModel.SelectedEmployee = _empRepository.FindEmployeeById(selectedId);

        if (viewModel.SelectedEmployee != null)
        {
            var department = _deptRepository.FindDepartmentById(
                viewModel.SelectedEmployee.DepartmentId
            );

            viewModel.SelectedDepartmentName = department?.DeptName;
        }
    }

    return viewModel;
}
    

    /// <summary>
    /// 社員更新画面に表示するFormModelを取得する
    /// </summary>
    public EmployeeFormModel? GetEditForm(int id)
    {
        var employee = _empRepository.FindEmployeeById(id);

        if (employee == null)
        {
            return null;
        }

        return new EmployeeFormModel
        {
            Id = employee.Id,
            EmployeeNumber = employee.EmployeeNumber,
            EmployeeName = employee.EmployeeName,
            Email = employee.Email,
            HireDate = employee.HireDate?.ToString("yyyy-MM-dd"),
            DepartmentId = employee.DepartmentId,
            Status = employee.Status,
            Mode = "Edit"
        };
    }

    /// <summary>
    /// 社員登録・更新確認画面に進めるか確認する
    /// </summary>
    public string? ValidateForConfirm(EmployeeFormModel form)
    {
        if (string.IsNullOrWhiteSpace(form.EmployeeNumber))
        {
            return "社員番号を入力してください。";
        }

        if (form.EmployeeNumber.Length > 20)
        {
            return "社員番号は20文字以内で入力してください。";
        }

        if (string.IsNullOrWhiteSpace(form.EmployeeName))
        {
            return "氏名を入力してください。";
        }

        if (form.EmployeeName.Length > 50)
        {
            return "氏名は50文字以内で入力してください。";
        }

        if (!string.IsNullOrWhiteSpace(form.Email) && form.Email.Length > 100)
        {
            return "メールアドレスは100文字以内で入力してください。";
        }

        if (form.Mode == "Edit")
        {
            if (_empRepository.ExistsEmployeeNumberExceptId(form.EmployeeNumber, form.Id))
            {
                return "入力された社員番号は既に登録されています。";
            }

            if (_empRepository.ExistsEmployeeNameExceptId(form.EmployeeName, form.Id))
            {
                return "入力された社員名は既に登録されています。";
            }

            
        }
        else
        {
            if (_empRepository.ExistsEmployeeNumber(form.EmployeeNumber))
            {
                return "入力された社員番号は既に登録されています。";
            }

            if (_empRepository.ExistsEmployeeName(form.EmployeeName))
            {
                return "入力された社員名は既に登録されています。";
            }

            if (_empRepository.ExistsEmail(form.Email))
            {
                return "入力されたメールアドレスは既に登録されています。";
            }
        }

        var department = _deptRepository.FindDepartmentById(form.DepartmentId);

        if (department == null)
        {
            return "入力された部門IDは存在しません。";
        }

        form.DepartmentName = department.DeptName;

        return null;
    }

    /// <summary>
    /// 社員情報を登録する
    /// </summary>
    public void RegisterEmployee(EmployeeFormModel form)
    {
        DateTime? hireDate = null;

        if (DateTime.TryParse(form.HireDate, out var parsedDate))
        {
            hireDate = DateTime.SpecifyKind(parsedDate, DateTimeKind.Utc);
        }

        var employee = new EmployeeEntity
        {
            EmployeeNumber = form.EmployeeNumber,
            EmployeeName = form.EmployeeName,
            Email = form.Email,
            HireDate = hireDate,
            DepartmentId = form.DepartmentId,
            Status = form.Status
        };

        _empRepository.RegisterEmployee(employee);
    }

    /// <summary>
    /// 社員情報を更新する
    /// </summary>
    public void UpdateEmployee(EmployeeFormModel form)
    {
        DateTime? hireDate = null;

        if (DateTime.TryParse(form.HireDate, out var parsedDate))
        {
            hireDate = DateTime.SpecifyKind(parsedDate, DateTimeKind.Utc);
        }

        var employee = new EmployeeEntity
        {
            Id = form.Id,
            EmployeeNumber = form.EmployeeNumber,
            EmployeeName = form.EmployeeName,
            Email = form.Email,
            HireDate = hireDate,
            DepartmentId = form.DepartmentId,
            Status = form.Status
        };

        _empRepository.UpdateEmployee(employee);
    }
}