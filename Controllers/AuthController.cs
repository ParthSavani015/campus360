using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Campus360.Classes;
using Campus360.Models;

namespace Campus360.Controllers;

public class AuthController : Controller
{

  private readonly IConfiguration _config;
  private readonly ClsSettings _settings;

  public AuthController(IConfiguration config)
  {
    _config = config;
    _settings = new ClsSettings(_config);
  }
  public IActionResult ForgotPasswordBasic() => View();

  [HttpGet]
  public IActionResult LoginBasic()
  {
    var company = _settings.GetCompany();

    ViewBag.CompanyLogo = company?.CompanyLogo;
    ViewBag.CompanyName = company?.CompanyName;

    return View();
  }


  [HttpPost]
  public IActionResult LoginBasic(string username, string password)
  {
    var clsAuth = new ClsAuth(_config);
    var user = clsAuth.ValidateUser(username, password);

    if (user != null && user.Id > 0)
    {
      // Save to session
      HttpContext.Session.SetString("Username", user.Username ?? "");
      HttpContext.Session.SetInt32("UserId", user.Id);
      HttpContext.Session.SetString("RoleId", user.RoleId.ToString());
      HttpContext.Session.SetString("UserImage", user.Image ?? "");

      // Generate JWT token
      var clsJwt = new ClsJwt(_config);
      string jwtToken = clsJwt.GenerateToken(user);

      // Store JWT token in cookie (HttpOnly for security)
      var cookieOptions = new CookieOptions
      {
        HttpOnly = true,
        Secure = !HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().IsDevelopment(), // Use HTTPS in production
        SameSite = SameSiteMode.Strict,
        Expires = DateTime.UtcNow.AddDays(1) // Match JWT expiration
      };
      Response.Cookies.Append("JWTToken", jwtToken, cookieOptions);

      // Also store in session for server-side access if needed
      HttpContext.Session.SetString("JWTToken", jwtToken);

      return RedirectToAction("Index", "Dashboards");
    }

    // Ensure no stale session remains
    HttpContext.Session.Remove("UserId");
    HttpContext.Session.Remove("Username");
    HttpContext.Session.Remove("UserImage");
    HttpContext.Session.Remove("RoleId");
    HttpContext.Session.Remove("JWTToken");
    Response.Cookies.Delete("JWTToken");

    ViewBag.Error = "Invalid Username or Password!";
    return View();
  }

  public IActionResult RegisterBasic() => View();

  public IActionResult Logout()
  {
    // Clear all session data
    HttpContext.Session.Remove("UserId");
    HttpContext.Session.Remove("Username");
    HttpContext.Session.Remove("UserImage");
    HttpContext.Session.Remove("RoleId");
    HttpContext.Session.Remove("JWTToken");

    // Clear entire session
    HttpContext.Session.Clear();

    // Clear JWT token cookie
    Response.Cookies.Delete("JWTToken");

    // Redirect to login page
    return RedirectToAction("LoginBasic", "Auth");
  }
}
