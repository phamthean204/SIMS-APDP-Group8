using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using SIMS.Core.Interfaces;

namespace SIMS.Web.Controllers;

public class AccountController : Controller
{
    private readonly IAuthService _authService;

    public AccountController(IAuthService authService) => _authService = authService;

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password, string? returnUrl = null)
    {
        var principal = await _authService.AuthenticateAsync(email, password);
        if (principal is null)
        {
            ViewBag.Error = "Invalid email or password.";
            return View();
        }

        await HttpContext.SignInAsync("SimsCookieAuth", principal);
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        if (principal.IsInRole("Student"))
            return RedirectToAction("Index", "Courses");

        return RedirectToAction("Index", "Students");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("SimsCookieAuth");
        return RedirectToAction(nameof(Login));
    }

    public IActionResult AccessDenied() => View();
}
