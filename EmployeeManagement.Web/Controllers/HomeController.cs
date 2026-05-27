using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Web.Controllers;

/// <summary>
/// ホーム画面を扱うController
/// </summary>
public class HomeController : Controller
{
    /// <summary>
    /// ホーム画面を表示する
    /// </summary>
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}