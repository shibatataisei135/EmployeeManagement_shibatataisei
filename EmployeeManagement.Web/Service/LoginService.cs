using EmployeeManagement.Web.Infrastructures.Repositories;

namespace EmployeeManagement.Web.Services;

/// <summary>
/// ログイン処理を行うService
/// </summary>
public class LoginService
{
    private readonly LoginRepository _loginRepository;

    public LoginService(LoginRepository loginRepository)
    {
        _loginRepository = loginRepository;
    }

    /// <summary>
    /// ログイン認証を行う
    /// </summary>
    public bool Authenticate(string? id, string? password)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            return false;
        }

        if (!int.TryParse(id, out int loginId))
        {
            return false;
        }

        var login = _loginRepository.FindById(loginId);

        if (login == null)
        {
            return false;
        }

        return login.Password == password;
    }
}