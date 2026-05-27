using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Web.Models;
using EmployeeManagement.Web.Services;

namespace EmployeeManagement.Web.Controllers;

/// <summary>
/// 部門情報の画面を扱うController
/// </summary>
public class DeptController : Controller
{
    private readonly DeptService _deptService;

    public DeptController(DeptService deptService)
    {
        _deptService = deptService;
    }

    /// <summary>
    /// 部門一覧画面を表示する
    /// </summary>
    [HttpGet]
    public IActionResult Index()
    {
        var departments = _deptService.GetDepartmentList();

        return View(departments);
    }

    /// <summary>
    /// 部門登録画面を表示する
    /// </summary>
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    /// <summary>
    /// 部門登録確認画面を表示する
    /// </summary>
    [HttpPost]
    public IActionResult Confirm(DeptFormModel form)
    {
        var errorMessage = _deptService.ValidateForConfirm(form);

        if (errorMessage != null)
        {
            ViewBag.ErrorMessage = errorMessage ?? "";
            return View("Create", form);
        }

        return View(form);
    }

    /// <summary>
    /// 部門情報を登録する
    /// </summary>
    [HttpPost]
    public IActionResult Register(DeptFormModel form)
    {
        _deptService.RegisterDepartment(form);

        return RedirectToAction("Complete");
    }

    /// <summary>
    /// 部門登録完了画面を表示する
    /// </summary>
    [HttpGet]
    public IActionResult Complete()
    {
        return View();
    }
    /// <summary>
/// 部門更新画面を表示する
/// </summary>
[HttpGet]
public IActionResult Edit(int id)
{
    var form = _deptService.GetEditForm(id);

    if (form == null)
    {
        return RedirectToAction("Index");
    }

    return View(form);
}

/// <summary>
/// 部門更新の最終確認画面を表示する
/// </summary>
[HttpPost]
public IActionResult UpdateFinalConfirm(DeptFormModel form)
{
    return View(form);
}

/// <summary>
/// 部門情報を更新する
/// </summary>
[HttpPost]
public IActionResult Update(DeptFormModel form)
{
    _deptService.UpdateDepartment(form);

    return RedirectToAction("UpdateComplete");
}

/// <summary>
/// 部門更新完了画面を表示する
/// </summary>
[HttpGet]
public IActionResult UpdateComplete()
{
    return View();
}
}