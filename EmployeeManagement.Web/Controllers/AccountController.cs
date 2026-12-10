
using EmployeeManagement.Web.ViewModels.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;

namespace EmployeeManagement.Web.Controllers;

[AllowAnonymous]
public class AccountController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AccountController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        LoginViewModel model,
        string? returnUrl = null)
    {
        if (!ModelState.IsValid)
            return View(model);

        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        var response = await client.PostAsJsonAsync(
            "api/auth/login",
            model
        );

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError(
                string.Empty,
                "Invalid email or password."
            );

            return View(model);
        }

        var authResponse =
            await response.Content.ReadFromJsonAsync<AuthApiResponseViewModel>();

        if (authResponse == null ||
            string.IsNullOrWhiteSpace(authResponse.Token))
        {
            ModelState.AddModelError(
                string.Empty,
                "Unable to complete login."
            );

            return View(model);
        }

        var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                authResponse.UserId ?? ""
            ),

            new Claim(
                ClaimTypes.Name,
                authResponse.Email ?? ""
            ),

            new Claim(
                ClaimTypes.Email,
                authResponse.Email ?? ""
            ),

            // Keep the JWT inside the encrypted authentication ticket.
            new Claim("AccessToken", authResponse.Token)
        };

        foreach (var role in authResponse.Roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        var principal = new ClaimsPrincipal(identity);

        var properties = new AuthenticationProperties
        {
            IsPersistent = false,
            ExpiresUtc = authResponse.Expiration.HasValue
                ? new DateTimeOffset(
                    DateTime.SpecifyKind(
                        authResponse.Expiration.Value,
                        DateTimeKind.Utc
                    )
                )
                : DateTimeOffset.UtcNow.AddMinutes(60)
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            properties
        );

        if (!string.IsNullOrEmpty(returnUrl) &&
            Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(
        RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        var response = await client.PostAsJsonAsync(
            "api/auth/register",
            model
        );

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError(
                string.Empty,
                "Registration failed. The email may already be registered."
            );

            return View(model);
        }

        TempData["Success"] = "Registration successful. Please log in.";

        return RedirectToAction(nameof(Login));
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> TestApiAuthentication()
    {
        var client = _httpClientFactory.CreateClient("EmployeeAPI");

        // Get JWT from the MVC login cookie
        var accessToken = User.FindFirst("AccessToken")?.Value;

        if (string.IsNullOrWhiteSpace(accessToken))
        {
            return Content(
                "JWT token not found. Please log out and log in again."
            );
        }

        // Attach JWT to the API request
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await client.GetAsync(
            "api/roletest/authenticated"
        );

        var content = await response.Content.ReadAsStringAsync();

        return Content(
            $"API Status: {(int)response.StatusCode}\n\n{content}"
        );
    }
}
