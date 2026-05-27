using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Web.Services;

namespace EmployeeManagement.Web.Controllers;

/// <summary>
/// ログイン・ログアウトを扱うController
/// </summary>
public class LoginController : Controller
{
    private readonly LoginService _loginService;

    public LoginController(LoginService loginService)
    {
        _loginService = loginService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string? id, string? password)
    {
        var result = _loginService.Authenticate(id, password);

        if (!result)
        {
            ViewBag.ErrorMessage = "社員IDまたはパスワードが正しくありません。";
            return View("Index");
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Logout()
    {
        return View();
    }
}