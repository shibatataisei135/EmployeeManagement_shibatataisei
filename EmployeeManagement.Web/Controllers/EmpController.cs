using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Web.Models;
using EmployeeManagement.Web.Services;

namespace EmployeeManagement.Web.Controllers;

/// <summary>
/// 社員情報の画面を扱うController
/// </summary>
public class EmpController : Controller
{
    private readonly EmpService _empService;

    public EmpController(EmpService empService)
    {
        _empService = empService;
    }

    /// <summary>
    /// 社員一覧画面を表示する
    /// </summary>
    [HttpGet]
    public IActionResult Index(int? selectedId)
    {
        var viewModel = _empService.GetIndexViewModel(selectedId);

        return View(viewModel);
    }

    /// <summary>
    /// 社員登録画面を表示する
    /// </summary>
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    /// <summary>
    /// 社員登録確認画面を表示する
    /// </summary>
    [HttpPost]
    public IActionResult Confirm(EmployeeFormModel form)
    {
        var errorMessage = _empService.ValidateForConfirm(form);

        if (errorMessage != null)
        {
            ViewBag.ErrorMessage = errorMessage;
            return View("Create", form);
        }

        return View(form);
    }

    /// <summary>
    /// 社員登録の最終確認画面を表示する
    /// </summary>
    [HttpPost]
    public IActionResult FinalConfirm(EmployeeFormModel form)
    {
        return View(form);
    }

    /// <summary>
    /// 社員情報を登録する
    /// </summary>
    [HttpPost]
    public IActionResult Register(EmployeeFormModel form)
    {
        _empService.RegisterEmployee(form);

        return RedirectToAction("Complete");
    }

    /// <summary>
    /// 社員登録完了画面を表示する
    /// </summary>
    [HttpGet]
    public IActionResult Complete()
    {
        return View();
    }
    /// <summary>
/// 社員更新画面を表示する
/// </summary>
[HttpGet]
public IActionResult Edit(int id)
{
    var form = _empService.GetEditForm(id);

    if (form == null)
    {
        return RedirectToAction("Index");
    }

    return View(form);
}

/// <summary>
/// 社員情報を更新する
/// </summary>
[HttpPost]
public IActionResult Update(EmployeeFormModel form)
{
    _empService.UpdateEmployee(form);

    return RedirectToAction("UpdateComplete");
}

/// <summary>
/// 社員更新完了画面を表示する
/// </summary>
[HttpGet]
public IActionResult UpdateComplete()
{
    return View();
}
/// <summary>
/// 社員更新の最終確認画面を表示する
/// </summary>
[HttpPost]
public IActionResult UpdateFinalConfirm(EmployeeFormModel form)
{
    return View(form);
}
}